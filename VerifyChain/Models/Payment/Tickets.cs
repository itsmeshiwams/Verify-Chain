using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VerifyChain.Models.Auth;

namespace VerifyChain.Models.Payment
{
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }   

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; } = 100m; 

        [Required]
        public int AllowedVerifications { get; set; } = 10; 

        [Required]
        public int UsedVerifications { get; set; } = 0;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; 
        // pending | paid | expired

        [MaxLength(200)]
        public string PaymentRefId { get; set; }  // Khalti reference ID

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiresAt { get; set; }

        // Navigation property (optional)
        public virtual User User { get; set; }
    }
}