using CommunityToolkit.Maui;
using MauiFinanceApp.Services;
using MauiFinanceApp.ViewModels;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MauiFinanceApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // -------------------------------
            // INJEÇÃO DE DEPENDÊNCIA
            // -------------------------------

            // DatabaseService como singleton (1 instância para todo o app)
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "financeiro.db3");
            builder.Services.AddSingleton(new DatabaseService(dbPath));

            // ViewModels como transient (nova instância a cada uso)
            builder.Services.AddTransient<FinanceiroViewModel>();

            // Páginas como transient para suportar DI
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<Views.FinanceiroPage>();
            builder.Services.AddTransient<Views.AnalisePage>();

            return builder.Build();
        }
    }
}
