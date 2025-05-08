using System.ComponentModel.DataAnnotations;

namespace Server.Models
{
    public class GiftPurchase
    {
      
        public string Name { get; set; }
  public int IdPurchase { get; set; }
        public int GiftId { get; set; }

        [Range(50, 500)]
        public int Price { get; set; }
        public string? Image { get; set; }
        public int? Amount { get; set; }
    }
}
