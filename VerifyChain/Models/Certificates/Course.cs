using System.ComponentModel.DataAnnotations;

namespace VerifyChain.Models.Certificates
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }   // e.g., "Blockchain 101"

        [MaxLength(500)]
        public string Description { get; set; }
        
        public float? CreditHours { get; set; }
        public float? CreditPoint { get; set; }


        public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
        public ICollection<Marks> Marks { get; set; } = new List<Marks>();
    }
}
