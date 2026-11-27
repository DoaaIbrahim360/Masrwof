using Masrwof.Components.Data;
using Masrwof.Components.interfaces;
using Masrwof.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Masrwof.Components.Services;
namespace Masrwof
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
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "masrwof.db");


            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"),
                ServiceLifetime.Scoped);

            builder.Services.AddScoped<IExpenseService, ExpenseService>();
            builder.Services.AddScoped<InterfaceCategory, CategoryService>();
            var app = builder.Build();
            if (File.Exists(dbPath)) File.Delete(dbPath);
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.EnsureCreated();
            }

            return app;
        }
    }
}
