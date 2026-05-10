using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Skill
    {
        [Key]
        public int SkillID { get; set; }

        public string Name { get; set; } = "";

        public int Damage { get; set; }

        public int ManaCost { get; set; }

        public int Cooldown { get; set; }

        public string Type { get; set; } = "";

        public bool IsMagic { get; set; }
    }
}