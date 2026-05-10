using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class PlayerSkill
    {
        [Key]
        public int PlayerSkillID { get; set; }

        public int PlayerID { get; set; }
        public int SkillID { get; set; }
        public int Level { get; set; }
    }
}