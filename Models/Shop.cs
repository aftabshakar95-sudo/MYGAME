using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Shop
    {
        [Key]
        public int ShopID { get; set; }

        public string Name { get; set; } = "";

        public string Location { get; set; } = "";
    }
}