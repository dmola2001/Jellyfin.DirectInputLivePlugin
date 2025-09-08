using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using MediaBrowser.Model.Plugins.UI;
using DirectInputLivePlugin.Services;

namespace DirectInputLivePlugin.Configuration
{
    public class PluginConfigurationPage : PluginConfigurationPageBase
    {
        private readonly DeviceDiscoveryService _deviceDiscovery;
        private readonly PluginConfiguration _config;

        public PluginConfigurationPage(DeviceDiscoveryService deviceDiscovery, PluginConfiguration config)
        {
            _deviceDiscovery = deviceDiscovery;
            _config = config;
        }

        public override string Name => "Direct Input Live";

        public override ConfigurationPageType ConfigurationPageType => ConfigurationPageType.PluginConfiguration;

        public override IReadOnlyList<UIElement> GetUiElements()
        {
            var videoDevices = _deviceDiscovery.GetVideoDevices();
            var audioDevices = _deviceDiscovery.GetAudioDevices();
            
            var videoOptions = new List<UIOption>();
            foreach (var device in videoDevices)
            {
                videoOptions.Add(new UIOption { Value = device, Name = device });
            }
            
            var audioOptions = new List<UIOption>();
            foreach (var device in audioDevices)
            {
                audioOptions.Add(new UIOption { Value = device, Name = device });
            }
            
            var elements = new List<UIElement>
            {
                new UISelect
                {
                    Id = "videoDevice",
                    Label = "Video Device",
                    Options = videoOptions,
                    Value = _config.VideoDevice
                },
                new UISelect
                {
                    Id = "audioDevice",
                    Label = "Audio Device",
                    Options = audioOptions,
                    Value = _config.AudioDevice
                },
                new UIText
                {
                    Id = "resolution",
                    Label = "Resolution (e.g., 1280x720)",
                    Value = _config.Resolution
                },
                new UINumber
                {
                    Id = "videoBitrate",
                    Label = "Video Bitrate (kbps)",
                    Value = _config.VideoBitrate
                },
                new UINumber
                {
                    Id = "audioBitrate",
                    Label = "Audio Bitrate (kbps)",
                    Value = _config.AudioBitrate
                },
                new UISelect
                {
                    Id = "preset",
                    Label = "Encoding Preset",
                    Options = new List<UIOption>
                    {
                        new UIOption { Value = "ultrafast", Name = "Ultrafast" },
                        new UIOption { Value = "superfast", Name = "Superfast" },
                        new UIOption { Value = "veryfast", Name = "Veryfast" },
                        new UIOption { Value = "faster", Name = "Faster" },
                        new UIOption { Value = "fast", Name = "Fast" },
                        new UIOption { Value = "medium", Name = "Medium" }
                    },
                    Value = _config.Preset
                },
                new UICheckbox
                {
                    Id = "enableStreaming",
                    Label = "Enable Streaming",
                    Value = _config.EnableStreaming
                }
            };
            
            return elements;
        }

        public override void SaveChanges(IReadOnlyList<UIElement> elements)
        {
            foreach (var element in elements)
            {
                switch (element.Id)
                {
                    case "videoDevice":
                        _config.VideoDevice = ((UISelect)element).Value;
                        break;
                    case "audioDevice":
                        _config.AudioDevice = ((UISelect)element).Value;
                        break;
                    case "resolution":
                        _config.Resolution = ((UIText)element).Value;
                        break;
                    case "videoBitrate":
                        _config.VideoBitrate = int.Parse(((UINumber)element).Value);
                        break;
                    case "audioBitrate":
                        _config.AudioBitrate = int.Parse(((UINumber)element).Value);
                        break;
                    case "preset":
                        _config.Preset = ((UISelect)element).Value;
                        break;
                    case "enableStreaming":
                        _config.EnableStreaming = ((UICheckbox)element).Value;
                        break;
                }
            }
            
            // Save configuration
            var configPath = Path.Combine(Plugin.Instance.ApplicationPaths.ConfigurationDirectory, "DirectInputLive.xml");
            var serializer = new XmlSerializer(typeof(PluginConfiguration));
            using (var writer = new StreamWriter(configPath))
            {
                serializer.Serialize(writer, _config);
            }
        }
    }
}