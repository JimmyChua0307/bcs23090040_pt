using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace bcs23090040_pt
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                // ▼ ADD THIS LINE BELOW ▼
                .UseMauiCommunityToolkit()
                // ▲ THIS INITIALIZES THE TOOLKIT ▲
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