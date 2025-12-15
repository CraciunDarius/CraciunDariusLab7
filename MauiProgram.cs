using Microsoft.Extensions.Logging;

namespace CraciunDariusLab7
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
            .ConfigureEssentials(essentials =>
             {
                 essentials
#if DEBUG
                     .AddAppAction("app_info", "App Info", icon: "appinfo")
                     .AddAppAction("browser_jump", "Browser Jump", icon: "browserj")
#endif
                     .UseMapServiceToken("AIzaSyBhvYh3NoS0cEHT4-KdYFODC3_fIzvGQ-s");
             });

#if DEBUG
            builder.Logging.AddDebug();
#endif


            return builder.Build();
        }
    }
}
