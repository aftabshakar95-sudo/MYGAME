using System;
using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class PlayerSkillCooldown
    {
        [Key]
        public int CooldownID { get; set; }

        public int PlayerID { get; set; }

        public int SkillID { get; set; }

        public DateTime LastUsed { get; set; }
    }
}