using Microsoft.EntityFrameworkCore;
using MYGame.Models;

namespace MYGame.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options)
            : base(options)
        {
        }

        public DbSet<Player> Players { get; set; }
        public DbSet<Enemy> Enemies { get; set; }
        public DbSet<Item> Items { get; set; }

        // Keep both names if other code uses either; both must be strongly typed.
        public DbSet<PlayerInventory> PlayerInventory { get; set; }
        public DbSet<PlayerInventory> PlayerInventories { get; set; }

        public DbSet<Skill> Skills { get; set; }
        public DbSet<PlayerSkill> PlayerSkills { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Quest> Quests { get; set; }
        public DbSet<PlayerQuest> PlayerQuests { get; set; }
        public DbSet<PlayerSkillCooldown> PlayerSkillCooldowns { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<ShopItem> Item { get; set; }
    }
}