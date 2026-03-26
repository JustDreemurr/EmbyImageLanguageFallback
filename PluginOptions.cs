using System.ComponentModel;
using Emby.Web.GenericEdit;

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
        public override string EditorTitle => "Image Language Fallback";

        public override string EditorDescription => "配置图片主选语言、候选语言、提供者过滤、日志等级与回退策略。";

        [DisplayName("启用插件")]
        [Description("关闭后将不再参与图片候选筛选与回退。")]
        public bool Enabled { get; set; } = true;

        [DisplayName("主选语言")]
        [Description("主图片语言，例如 zh-CN、ja、en。")]
        public string PrimaryLanguage { get; set; } = "zh-CN";

        [DisplayName("候选语言")]
        [Description("当主语言图片缺失时用于补位的备选语言，例如 ja、en。")]
        public string FallbackLanguage { get; set; } = "ja";

        [DisplayName("允许无语言图片")]
        [Description("若开启，则会额外保留未标记语言的图片作为最后补位。")]
        public bool IncludeLanguageNeutralImages { get; set; } = true;

        [DisplayName("将候选语言伪装为英文")]
        [Description("开启后，最终入选的候选语言图片会在返回给 Emby 前改写为英语标签，以提高被 Emby 自动采纳的概率。")]
        public bool RewriteSelectedFallbackImagesAsEnglish { get; set; } = true;

        [DisplayName("启用 TheMovieDb")]
        [Description("允许从 TheMovieDb 获取图片候选。")]
        public bool EnableTheMovieDb { get; set; } = true;

        [DisplayName("启用 FanArt")]
        [Description("允许从 FanArt 获取图片候选。")]
        public bool EnableFanArt { get; set; } = true;

        [DisplayName("启用 TheTVDB")]
        [Description("允许从 TheTVDB 获取图片候选。")]
        public bool EnableTheTVDB { get; set; } = true;

        [DisplayName("启用 ProviderManager 兜底")]
        [Description("当无法直接调用上游 provider 时，允许退回旧的 ProviderManager 查询路径。排错时可关闭。")]
        public bool EnableProviderManagerFallback { get; set; } = true;

        [DisplayName("日志等级")]
        [Description("控制插件输出日志的详细程度。")]
        public PluginLogLevel LogLevel { get; set; } = PluginLogLevel.Info;
    }
}
