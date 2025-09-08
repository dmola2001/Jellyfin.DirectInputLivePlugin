using MediaBrowser.Model.Plugins;

namespace DirectInputLivePlugin.Configuration
{
    public class PluginConfiguration : BasePluginConfiguration
    {
        public string VideoDevice { get; set; } = "";
        public string AudioDevice { get; set; } = "";
        public string VideoCodec { get; set; } = "libx264";
        public string AudioCodec { get; set; } = "aac";
        public int VideoBitrate { get; set; } = 3000;
        public int AudioBitrate { get; set; } = 128;
        public string Resolution { get; set; } = "1280x720";
        public string Preset { get; set; } = "veryfast";
        public string EncodingMode { get; set; } = "CBR";
        public int Crf { get; set; } = 23;
        public bool EnableStreaming { get; set; } = true;
    }
}