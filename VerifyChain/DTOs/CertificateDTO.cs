using System.ComponentModel.DataAnnotations;
using VerifyChain.Models.Auth;

namespace VerifyChain.DTOs
{
    public class RegisterCertificateDTO
    {

        [Required]
        public string Title { get; set; }   

        [Required]
        public int IssuerId { get; set; }  
        [Required]
        public int BelongsToUserID { get; set; }    
        
        
        [Required]
        public List<MarksCreateDto> Marks { get; set; } = new();  

    }
    
    public class MarksCreateDto
    {
        [Required]
        public int CourseId { get; set; }  

        [Required]
        public int ObtainedMarks { get; set; } 
    }

    
   
    
    public class RevokeCertificateDTO
    {
        [Required]
        public int Id { get; set; }

        public string? Reason { get; set; }
    }
    
    public class UpdateCertificateDTO
    {
        [Required]
        public int Id { get; set; }

        [MaxLength(255)]
        public string? Title { get; set; }

        [Url]
        public string? CertificateUrl { get; set; }
    }
}
