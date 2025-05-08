using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Server.Models
{
    public class Gift
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        
        public int? CategoryId { get; set; }
        public int? DonorId { get; set; }
        [Range(50, 500)]
        public int Price { get; set; }
        public string? Image { get; set; }
        public int? WinnerId { get; set; }

        [JsonIgnore]//++
        [ForeignKey("WinnerId")]
        public virtual User? User { get; set; }

        [JsonIgnore]//++
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
        [JsonIgnore]//++
        [ForeignKey("DonorId")]
        public virtual Donor? Donor { get; set; }


    }
}
