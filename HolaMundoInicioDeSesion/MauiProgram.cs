using Microsoft.Extensions.Logging;
using HolaMundoInicioDeSesion.Services;

namespace HolaMundoInicioDeSesion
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
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            //builder.Services.AddSingleton<InicioDeSesionService>();
            builder.Services.AddSingleton<InicioDeSesionService>();

            return builder.Build();
        }
    }
}
