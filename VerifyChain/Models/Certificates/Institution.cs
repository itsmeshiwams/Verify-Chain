using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VerifyChain.Models.Certificates
{
    public enum InstitutionType
    {
        [Display(Name = "University", ShortName = "UNIV")]
        University = 1,
        [Display(Name = "Board", ShortName = "BOARD")]
        Board = 2,
        [Display(Name = "College", ShortName = "COLL")]
        College = 3,
        [Display(Name = "School", ShortName = "SCH")]
        School = 4,
        [Display(Name = "Technical Institute", ShortName = "TECH")]
        TechnicalInstitute = 5,
        [Display(Name = "Training Center", ShortName = "TRAIN")]
        TrainingCenter = 6,
        [Display(Name = "Other", ShortName = "OTHER")]
        Other = 7
    }

    public class Institution
    {
        [Key]
        public int Id { get; set; } 
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string ShortCode { get; set; } = null!;

        [Required]
        public InstitutionType Type { get; set; }

        [Required]
        [MaxLength(100)]
        public string Country { get; set; } = "Nepal";

        public bool IsVerified { get; set; } = true;
        

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Address { get; set; } = "";
        [NotMapped]
        public string TypeName => Type.ToString();
    }
}
