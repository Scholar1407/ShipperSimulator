using Microsoft.EntityFrameworkCore;
using UnityEngine;
using System.IO;

public class GameDbContext : DbContext
{
    public DbSet<DeliveryLog> DeliveryLogs { get; set; }
    public DbSet<PlayerProfile> PlayerProfiles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.Combine(Application.persistentDataPath, "game.db");

        // Kết nối tới SQLite
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}
