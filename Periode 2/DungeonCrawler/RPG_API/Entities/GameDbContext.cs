using Microsoft.EntityFrameworkCore;
using Game.Domain.Entities;
using GameEntity = Game.Domain.Entities.Game;

namespace Game.Domain;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameEntity> Games { get; set; }
    public DbSet<Player> Players { get; set; }
}