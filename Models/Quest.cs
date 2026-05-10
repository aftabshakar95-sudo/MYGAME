using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Quest
    {
        [Key]
        public int QuestID { get; set; }

        public required string Title { get; set; }

        public required string Description { get; set; }

        public int RequiredKills { get; set; }

        public string TargetEnemy { get; set; } = "";

        public int RewardXP { get; set; }

        public int RewardGold { get; set; }
    }
}