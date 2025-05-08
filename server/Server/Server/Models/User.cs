using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Server.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        [MaxLength(14)]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string Email { get; set; }
       
        [MinLength(8)]

        [MaxLength(256)]
        public string Password { get; set; }
        [JsonIgnore]
        
        public string? Role { get; set; } = "User";

      

    }
}
