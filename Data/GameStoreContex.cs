using firstAppAsp.Models;

using Microsoft.EntityFrameworkCore;

namespace firstAppAsp.Data;

public class GameStoreContex(DbContextOptions<GameStoreContex> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
}