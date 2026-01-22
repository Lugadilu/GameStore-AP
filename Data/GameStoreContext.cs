using System;
using GameStore.Ap.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Ap.Data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options) 
: DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
}
