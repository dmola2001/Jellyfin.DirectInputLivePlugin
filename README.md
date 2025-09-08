# Direct Input Live Plugin for Jellyfin

This plugin allows streaming from USB cameras and capture cards to Jellyfin Live TV using FFmpeg and DirectShow on Windows.

## Features

- Device discovery for video and audio inputs
- Configurable streaming settings (bitrate, resolution, codec, etc.)
- Integration with Jellyfin Live TV
- Web interface for configuration

## Installation

1. Build the plugin using .NET 6.0 SDK
2. Copy the built DLL to Jellyfin's plugins directory
3. Restart Jellyfin
4. Configure the plugin from Dashboard → Plugins → Direct Input Live

## Requirements

- Windows OS (uses DirectShow)
- FFmpeg installed and available in PATH
- Jellyfin 10.8.x or later
- .NET 6.0 Runtime

## Configuration

1. Select your video and audio devices from the dropdown menus
2. Configure streaming settings (bitrate, resolution, codec)
3. Enable streaming and save settings
4. The stream will be available in Live TV as "USB Camera Input"

## Troubleshooting

- Ensure FFmpeg is properly installed and accessible
- Check device permissions for camera and microphone access
- View Jellyfin logs for any error messages

## Support

For issues and questions, please open an issue on the GitHub repository.