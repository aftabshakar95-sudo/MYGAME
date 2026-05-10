using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class PlayerInventory
    {
        [Key]
        public int InventoryID { get; set; }

        public int PlayerID { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
    }
}