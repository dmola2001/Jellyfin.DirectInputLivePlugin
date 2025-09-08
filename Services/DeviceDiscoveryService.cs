using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DirectInputLivePlugin.Services
{
    public class DeviceDiscoveryService
    {
        public List<string> GetVideoDevices()
        {
            return GetDevices("video");
        }

        public List<string> GetAudioDevices()
        {
            return GetDevices("audio");
        }

        private List<string> GetDevices(string deviceType)
        {
            var devices = new List<string>();
            
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = "-list_devices true -f dshow -i dummy",
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    }
                };
                
                process.Start();
                var output = process.StandardError.ReadToEnd();
                process.WaitForExit();
                
                // Parse output to find devices
                string pattern = deviceType == "video" 
                    ? @"\]\s*""([^""]+)""\s*\(video\)"
                    : @"\]\s*""([^""]+)""\s*\(audio\)";
                
                var matches = Regex.Matches(output, pattern);
                foreach (Match match in matches)
                {
                    if (match.Success && !string.IsNullOrEmpty(match.Groups[1].Value))
                    {
                        devices.Add(match.Groups[1].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                Plugin.Instance.Logger.Error($"Error discovering {deviceType} devices: {ex.Message}");
            }
            
            return devices;
        }
    }
}