using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Enemy
    {
        [Key]
        public int EnemyID { get; set; }

        public string Name { get; set; } = "";

        public int Level { get; set; }

        public int HP { get; set; }

        public int MaxHP { get; set; }

        public int Attack { get; set; }

        public int Defense { get; set; }

        public int Speed { get; set; }

        public int XPReward { get; set; }

        public int GoldReward { get; set; }

        public bool IsAlive { get; set; } = true;
    }
}