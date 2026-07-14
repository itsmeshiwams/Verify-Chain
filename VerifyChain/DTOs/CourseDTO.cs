using System.ComponentModel.DataAnnotations;

namespace VerifyChain.DTOs
{
   

    public class CreateCourseRequest
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public float? CreditHours { get; set; }
        public float? CreditPoint { get; set; }
    }

    public class UpdateCourseRequest
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public float? CreditHours { get; set; }
        public float? CreditPoint { get; set; }
    }
}