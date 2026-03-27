using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using Emby.Web.GenericEdit.Common;
using Emby.Web.GenericEdit;
using MediaBrowser.Model.Attributes;

namespace EmbyImageLanguageFallback
{
    public enum PluginLogLevel
    {
        Error = 0,
        Warning = 1,
        Info = 2
    }

    public class PluginOptions : EditableOptionsBase
    {
        private static readonly IReadOnlyList<LanguageOptionGroup> LanguageGroups = new[]
        {
            new LanguageOptionGroup("zh-Hans", "简体中文", "zh", "zh-CN", "zh_CN", "zh-SG", "zh_SG", "zho", "chi", "chinese"),
            new LanguageOptionGroup("zh-Hant-TW", "繁體中文（台灣）", "zh-TW", "zh_TW", "zhTW", "zhtw", "zh-Hant", "zh-Hant-TW", "zh_Hant_TW", "traditional chinese"),
            new LanguageOptionGroup("zh-Hant-HK", "繁體中文（香港）", "zh-HK", "zh_HK", "zh-Hant-HK", "zh_Hant_HK"),
            new LanguageOptionGroup("ja", "日语", "ja", "ja-JP", "ja_JP", "jpn", "japanese"),
            new LanguageOptionGroup("en", "英语", "en", "en-US", "en_US", "eng", "english"),
            new LanguageOptionGroup("ko", "韩语", "ko", "ko-KR", "ko_KR", "kor", "korean"),
            new LanguageOptionGroup("de", "德语", "de", "de-DE", "de_DE", "deu", "ger", "german"),
            new LanguageOptionGroup("fr", "法语", "fr", "fr-FR", "fr_FR", "fra", "fre", "french"),
            new LanguageOptionGroup("es", "西班牙语", "es", "es-ES", "es_ES", "spa", "spanish")
        };

        public override string EditorTitle => "Image Language Fallback";

        public override string EditorDescription => "配置图片主选语言、候选语言、提供者过滤、日志等级与回退策略。";

        [DisplayName("启用插件")]
        [Description("关闭后将不再参与图片候选筛选与回退。")]
        public bool Enabled { get; set; } = true;

        [DisplayName("主选语言")]
        [Description("可多选。命中任一主选语言时，将保持原语言标签返回给 Emby。")]
        [EditMultilSelect]
        [SelectItemsSource(nameof(LanguageOptions))]
        public string PrimaryLanguages { get; set; } = "zh-CN";

        [DisplayName("候选语言")]
        [Description("可多选。命中任一候选语言时，将在返回给 Emby 前统一改写为英文标签。")]
        [EditMultilSelect]
        [SelectItemsSource(nameof(LanguageOptions))]
        public string FallbackLanguages { get; set; } = "ja";

        [DisplayName("允许无语言图片")]
        [Description("若开启，则会额外保留未标记语言的图片作为最后补位。")]
        public bool IncludeLanguageNeutralImages { get; set; } = true;

        [DisplayName("将候选语言伪装为英文")]
        [Description("开启后，最终入选的候选语言图片会在返回给 Emby 前改写为英语标签，以提高被 Emby 自动采纳的概率。")]
        public bool RewriteSelectedFallbackImagesAsEnglish { get; set; } = true;

        [DisplayName("启用的图片提供者")]
        [Description("可多选。仅从选中的远程图片提供者获取候选。")]
        [EditMultilSelect]
        [SelectItemsSource(nameof(ProviderOptions))]
        public string EnabledProviders { get; set; } = "TheMovieDb,FanArt,TheTVDB";

        [DisplayName("启用 ProviderManager 兜底")]
        [Description("当无法直接调用上游 provider 时，允许退回旧的 ProviderManager 查询路径。排错时可关闭。")]
        public bool EnableProviderManagerFallback { get; set; } = true;

        [DisplayName("日志等级")]
        [Description("控制插件输出日志的详细程度。")]
        public PluginLogLevel LogLevel { get; set; } = PluginLogLevel.Info;

        [Browsable(false)]
        public IEnumerable<EditorSelectOption> LanguageOptions => LanguageGroups
            .Select(group => new EditorSelectOption(group.CanonicalValue, group.DisplayName));

        [Browsable(false)]
        public IEnumerable<EditorSelectOption> ProviderOptions => new[]
        {
            new EditorSelectOption("TheMovieDb", "TheMovieDb"),
            new EditorSelectOption("FanArt", "FanArt"),
            new EditorSelectOption("TheTVDB", "TheTVDB")
        };

        public string[] GetPrimaryLanguages()
        {
            return SplitMultiValue(PrimaryLanguages);
        }

        public string[] GetFallbackLanguages()
        {
            return SplitMultiValue(FallbackLanguages);
        }

        public string[] GetEnabledProviders()
        {
            return SplitMultiValue(EnabledProviders);
        }

        private string[] SplitMultiValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? new string[0]
                : value.Split(',')
                    .Select(i => i.Trim())
                    .Where(i => !string.IsNullOrWhiteSpace(i))
                    .Select(NormalizeLanguageGroup)
                    .Distinct(System.StringComparer.OrdinalIgnoreCase)
                    .ToArray();
        }

        private string NormalizeLanguageGroup(string value)
        {
            var canonicalValue = GetCanonicalLanguageValue(value);
            return string.IsNullOrWhiteSpace(canonicalValue) ? value?.Trim() : canonicalValue;
        }

        public static string GetCanonicalLanguageValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            var group = LanguageGroups.FirstOrDefault(i => i.Matches(trimmed));
            return group?.CanonicalValue ?? trimmed;
        }

        public static IReadOnlyCollection<string> GetLanguageAliases(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Array.Empty<string>();
            }

            var trimmed = value.Trim();
            var group = LanguageGroups.FirstOrDefault(i => i.Matches(trimmed));
            return group?.Aliases ?? new[] { trimmed };
        }

        private sealed class LanguageOptionGroup
        {
            public LanguageOptionGroup(string canonicalValue, string displayName, params string[] aliases)
            {
                CanonicalValue = canonicalValue;
                DisplayName = displayName;
                Aliases = new[] { canonicalValue }
                    .Concat(aliases ?? Array.Empty<string>())
                    .Where(i => !string.IsNullOrWhiteSpace(i))
                    .Select(i => i.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }

            public string CanonicalValue { get; }

            public string DisplayName { get; }

            public IReadOnlyCollection<string> Aliases { get; }

            public bool Matches(string value)
            {
                return !string.IsNullOrWhiteSpace(value)
                    && Aliases.Any(i => string.Equals(i, value.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
