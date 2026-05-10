using System.ComponentModel.DataAnnotations;

namespace MYGame.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }

        public int PlayerID { get; set; }
        public int Amount { get; set; }
        public string Type { get; set; } = "";
        public string Reason { get; set; } = "";
    }
}