using System.Diagnostics;
using System.Threading.Tasks;
using DirectInputLivePlugin.Configuration;
using MediaBrowser.Model.Serialization;

namespace DirectInputLivePlugin.Services
{
    public class FFmpegService
    {
        private Process _ffmpegProcess;
        private readonly IXmlSerializer _xmlSerializer;
        private readonly IApplicationPaths _applicationPaths;
        
        public FFmpegService(IXmlSerializer xmlSerializer, IApplicationPaths applicationPaths)
        {
            _xmlSerializer = xmlSerializer;
            _applicationPaths = applicationPaths;
        }
        
        public string BuildFFmpegCommand(PluginConfiguration config)
        {
            if (string.IsNullOrEmpty(config.VideoDevice) || string.IsNullOrEmpty(config.AudioDevice))
            {
                throw new Exception("Video or audio device not configured");
            }
            
            var videoDevice = config.VideoDevice;
            var audioDevice = config.AudioDevice;
            
            var command = $"-f dshow -i video=\"{videoDevice}\":audio=\"{audioDevice}\" " +
                         $"-c:v {config.VideoCodec} -preset {config.Preset} ";
            
            if (config.EncodingMode == "CBR")
            {
                command += $"-b:v {config.VideoBitrate}k ";
            }
            else
            {
                command += $"-crf {config.Crf} ";
            }
            
            command += $"-s {config.Resolution} " +
                      $"-c:a {config.AudioCodec} -b:a {config.AudioBitrate}k " +
                      $"-f mpegts pipe:1";
            
            return command;
        }
        
        public async Task StartStreaming(string ffmpegCommand)
        {
            await StopStreaming();
            
            _ffmpegProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = ffmpegCommand,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };
            
            _ffmpegProcess.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Plugin.Instance.Logger.Debug($"FFmpeg: {e.Data}");
                }
            };
            
            _ffmpegProcess.Start();
            _ffmpegProcess.BeginErrorReadLine();
        }
        
        public async Task StopStreaming()
        {
            if (_ffmpegProcess != null && !_ffmpegProcess.HasExited)
            {
                _ffmpegProcess.Kill();
                await _ffmpegProcess.WaitForExitAsync();
            }
        }
    }
}