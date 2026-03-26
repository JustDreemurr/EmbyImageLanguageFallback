using System;
using MediaBrowser.Common;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace EmbyImageLanguageFallback
{
    public class Plugin : BasePluginSimpleUI<PluginOptions>
    {
        public static Plugin Instance { get; private set; }

        public override string Name => "Image Language Fallback";

        public override Guid Id => new Guid("8E4E1A47-3D57-4E53-B91D-7C30A93A4F11");

        public override string Description => "为 Emby 图片刮削添加主语言与备选语言回退。";

        public Plugin(IApplicationHost applicationHost)
            : base(applicationHost)
        {
            Instance = this;
        }

        public PluginOptions CurrentOptions => GetOptions();
    }
}
