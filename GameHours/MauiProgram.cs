using Microsoft.Extensions.Logging;

namespace GameHours
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
<<<<<<< HEAD

=======
>>>>>>> 7f633e21e808b10e0c6daa260cc4a62616fa81b2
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

            return builder.Build();
        }
    }
}
