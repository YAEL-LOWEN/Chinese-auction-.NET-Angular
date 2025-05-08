using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Server.Models
{
    public class Donor
    {
        
        [Key]
        public int Id { get; set; }
        public string? FullName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Range(100000000, 999999999, ErrorMessage = "תעודת זהות חייבת להיות באורך 9 ספרות.")]
        public int NumberID { get; set; }
        [MaxLength(14)]
        public string? PhoneNumber { get; set; }
        [JsonIgnore]  ///+
        public virtual ICollection<Gift> MyGift { get; set; } = new List<Gift>();

    }
}
