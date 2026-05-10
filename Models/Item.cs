using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Item
    {
        [Key]
        public int ItemID { get; set; }

        public string Name { get; set; } = "";

        // Weapon / Armor / Potion
        public string Type { get; set; } = "";

        // Weapon Damage
        public int Damage { get; set; }

        // Armor Defense
        public int Defense { get; set; }

        // Potion Heal
        public int HealAmount { get; set; }

        public int Price { get; set; }

        // RPG Quality
        public string Rarity { get; set; } = "";

        public int RequiredLevel { get; set; }

    }
}