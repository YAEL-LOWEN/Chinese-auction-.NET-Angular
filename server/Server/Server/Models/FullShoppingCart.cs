using System.ComponentModel.DataAnnotations;

namespace Server.Models
{
    public class FullShoppingCart
    {
        [Key]
        public int Id { get; set; }
        public FullGift Gift { get; set; }
        public int? Amount { get; set; }
    }
}
