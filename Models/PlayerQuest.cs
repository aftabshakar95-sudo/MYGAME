using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class PlayerQuest
    {
        [Key]
        public int PlayerQuestID { get; set; }

        public int PlayerID { get; set; }

        public int QuestID { get; set; }

        public int Kills { get; set; }

        public bool IsCompleted { get; set; }
    }
}