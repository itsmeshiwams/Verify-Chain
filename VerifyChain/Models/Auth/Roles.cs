using System.ComponentModel.DataAnnotations;

namespace VerifyChain.Models.Auth
{
    public class Roles
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
