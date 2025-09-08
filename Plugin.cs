using System;
using System.IO;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using DirectInputLivePlugin.Configuration;
using DirectInputLivePlugin.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DirectInputLivePlugin
{
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        public static Plugin Instance { get; private set; }
        
        private readonly DeviceDiscoveryService _deviceDiscovery;
        private readonly FFmpegService _ffmpegService;
        private readonly LiveTvService _liveTvService;

        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer) 
            : base(applicationPaths, xmlSerializer)
        {
            Instance = this;
            
            _deviceDiscovery = new DeviceDiscoveryService();
            _ffmpegService = new FFmpegService(xmlSerializer, applicationPaths);
            _liveTvService = new LiveTvService(_ffmpegService, Configuration);
        }

        public override string Name => "Direct Input Live";

        public override string Description => "Stream from direct input devices (USB cameras, capture cards) to Live TV";

        public override void UpdateConfiguration(BasePluginConfiguration configuration)
        {
            base.UpdateConfiguration(configuration);
            
            // إعادة تحميل الإعدادات عند التحديث
            _liveTvService.UpdateConfiguration((PluginConfiguration)configuration);
        }
        
        public DeviceDiscoveryService GetDeviceDiscoveryService()
        {
            return _deviceDiscovery;
        }
        
        public FFmpegService GetFFmpegService()
        {
            return _ffmpegService;
        }
        
        public LiveTvService GetLiveTvService()
        {
            return _liveTvService;
        }
        
        public IEnumerable<PluginPageInfo> GetPages()
        {
            return new[]
            {
                new PluginPageInfo
                {
                    Name = "DirectInputLive",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html"
                }
            };
        }
    }
}