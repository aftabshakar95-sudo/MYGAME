using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class ShopItem
    {
        [Key]
        public int ShopItemID { get; set; }

        public int ShopID { get; set; }

        public int ItemID { get; set; }

        public int Stock { get; set; }
    }
}