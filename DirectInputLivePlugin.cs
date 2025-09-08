using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace DirectInputLivePlugin
{
    public class DirectInputLivePlugin : IPluginAssembly
    {
        public void RegisterServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<Plugin>();
            serviceCollection.AddSingleton<DeviceDiscoveryService>();
            serviceCollection.AddSingleton<FFmpegService>();
            serviceCollection.AddSingleton<LiveTvService>();
        }
    }
}