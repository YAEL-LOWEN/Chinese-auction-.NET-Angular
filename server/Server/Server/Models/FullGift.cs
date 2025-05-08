using System.ComponentModel.DataAnnotations;

namespace Server.Models
{
    public class FullGift
    {
        [Key]
        public int Id { get; set; }
       [MaxLength(14)]
        public string Name { get; set; }
        [MaxLength(15)]
        public string? CategoryName { get; set; }
        public string? DonorName { get; set; }
        [Range(50,550)]
        public int Price { get; set; }
        public string? Image { get; set; }

        public string? WinnerName { get; set; }

    }
}
