using System.ComponentModel.DataAnnotations;

namespace Server.Models
{
    public class Category
    {
        [Required]
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(15)]
        public string Name { get; set; }
    }
}
