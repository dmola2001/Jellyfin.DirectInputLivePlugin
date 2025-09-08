using System.Collections.Generic;
using System.Threading.Tasks;
using DirectInputLivePlugin.Services;
using MediaBrowser.Model.Services;
using DirectInputLivePlugin.Configuration;

namespace DirectInputLivePlugin.Api
{
    [Route("/DirectInputLive/Devices/Video", "GET")]
    public class GetVideoDevices : IReturn<List<string>> { }

    [Route("/DirectInputLive/Devices/Audio", "GET")]
    public class GetAudioDevices : IReturn<List<string>> { }

    [Route("/DirectInputLive/Stream", "GET")]
    public class GetLiveStream { }

    public class DirectInputLiveApi : IService
    {
        private readonly DeviceDiscoveryService _deviceDiscovery;
        private readonly FFmpegService _ffmpegService;
        private readonly PluginConfiguration _config;

        public DirectInputLiveApi(DeviceDiscoveryService deviceDiscovery, FFmpegService ffmpegService, PluginConfiguration config)
        {
            _deviceDiscovery = deviceDiscovery;
            _ffmpegService = ffmpegService;
            _config = config;
        }

        public object Get(GetVideoDevices request)
        {
            return _deviceDiscovery.GetVideoDevices();
        }

        public object Get(GetAudioDevices request)
        {
            return _deviceDiscovery.GetAudioDevices();
        }

        public async Task<object> Get(GetLiveStream request)
        {
            if (!_config.EnableStreaming)
            {
                throw new HttpError(System.Net.HttpStatusCode.ServiceUnavailable, "Streaming is disabled");
            }

            var command = _ffmpegService.BuildFFmpegCommand(_config);
            await _ffmpegService.StartStreaming(command);
            
            return new StreamResponse(_ffmpegService.GetStream(), "video/MP2T");
        }
    }
}