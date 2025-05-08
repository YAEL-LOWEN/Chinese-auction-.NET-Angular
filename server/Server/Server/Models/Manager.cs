using System.ComponentModel.DataAnnotations;

namespace Server.Models
{
    public class Manager
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        [MaxLength(14)]
        public string? PhoneNumber { get; set; }
        [MaxLength(9)]
        [MinLength(9)]
        public int? NumberID { get; set; }

        public string Email { get; set; }
        [MinLength(14)]
        
        public string Password { get; set; }
    }
}
