using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Player
    {
        [Key]
        public int PlayerID { get; set; }

        public string Name { get; set; } = "";

        public int Level { get; set; } = 1;

        public int XP { get; set; } = 0;

        public int Gold { get; set; } = 100;

        public int HP { get; set; } = 100;

        public int MaxHP { get; set; } = 100;

        public int Mana { get; set; } = 50;

        public int MaxMana { get; set; } = 50;

        public int Strength { get; set; } = 10;

        public int Defense { get; set; } = 10;

        public int Agility { get; set; } = 10;

        public bool IsAlive { get; set; } = true;
        public int? EquippedWeaponID { get; set; }

        public int? EquippedArmorID { get; set; }

    }
}