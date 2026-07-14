using System.ComponentModel.DataAnnotations;

namespace VerifyChain.Models.Auth;



public class User
{
    [Key]
    public int Id { get; set; } 

    [Required, EmailAddress]
    public string Email { get; set; }
    
    [Required]
    public string Name { get; set; }

    [Required]
    public string PasswordHash { get; set; }  // Store securely hashed password
    

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    [Required]
    public int RoleID { get; set; }
    public Roles Role { get; set; }
    
    public string? PhotoCID { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; }
}