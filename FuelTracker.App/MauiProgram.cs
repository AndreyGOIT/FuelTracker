using FuelTracker.App.Services;
using FuelTracker.App.ViewModels;
using FuelTracker.App.Views;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.Extensions.DependencyInjection;




namespace FuelTracker.App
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
            
            builder.Services.AddHttpClient<IFuelApiService, FuelApiService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5142/");
            });

            builder.Services.AddTransient<FuelListViewModel>();
            builder.Services.AddTransient<FuelListPage>();



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
