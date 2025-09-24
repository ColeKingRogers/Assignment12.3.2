using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Assignment12._3._2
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
            builder.Services.AddDbContext<Data.LeaderboardDataContext>(options=>
            {
                options.UseSqlite("Data Source=leaderboard.db");
            });
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<Data.LeaderboardDataContext>();
                context.Database.EnsureCreated();
                if(!context.Leaderboards.Any())
                {
                    context.Leaderboards.AddRange(
                        new Models.Leaderboard { PlayerName = "Alice", Score = 100 },
                        new Models.Leaderboard { PlayerName = "Bob", Score = 150 },
                        new Models.Leaderboard { PlayerName = "Charlie", Score = 200 }
                    );
                    context.SaveChanges();
                }
            }
#endif

            return app;
        }
    }
}
