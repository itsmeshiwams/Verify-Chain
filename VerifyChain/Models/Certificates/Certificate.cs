using System.ComponentModel.DataAnnotations;
using VerifyChain.Models.Auth;

namespace VerifyChain.Models.Certificates
{
    public class Certificate
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Title { get; set; }
        
        [Required]       
        public int UserID { get; set; }
        public User User { get; set; }
        

        [Required]
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public int IssuerId { get; set; }  
        public Institution Issuer { get; set; }  

        [Required]
        public string? CertificateHash { get; set; }  // Hash used for verification (on/off-chain)

        public string? BlockchainTxId { get; set; }  // Transaction ID (if stored on blockchain)

        public string? CertificateUrl { get; set; }  // Link to view/download certificate
        
        public bool IsRevoked { get; set; } = false;
        
        public ICollection<Marks> Marks { get; set; } = new List<Marks>();

    }
}
