using System;
using GameStore.Ap.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Ap.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider
                      .GetRequiredService<GameStoreContext>();
        db.Database.Migrate();
    }
    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration
            .GetConnectionString("Gamestore");
          
builder.Services.AddSqlite<GameStoreContext>(
    connString,
    optionsAction: options => options.UseSeeding((Context, _) =>
    {
        if (!Context.Set<Genre>().Any())
        {
            Context.Set<Genre>().AddRange(
                new Genre { Name = "Action" },
                new Genre { Name = "Adventure" },
                new Genre { Name = "RPG" },
                new Genre { Name = "Strategy" },
                new Genre { Name = "Simulation" }
            );
            Context.SaveChanges();
        }
    })
    );

    }
}
