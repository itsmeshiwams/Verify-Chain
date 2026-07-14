namespace VerifyChain.DTOs;

using System.ComponentModel.DataAnnotations;
using VerifyChain.Models.Auth;

public class RegisterDTO
{
    [Required]
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; }
    
    [Required]
    public int RoleID { get; set; }
}

public class LoginDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}

public class RefreshTokenDTO
{
    [Required]
    public string RefreshToken { get; set; }
}

public class LogoutDTO
{
    [Required]
    public string RefreshToken { get; set; }
}

public class RoleDTO
{
    public int RoleId { get; set; }
    public string RoleName { get; set; }
}

public class RoleIdDTO
{
    public int RoleId { get; set; }
}

public class RoleNameDto
{
    public string RoleName { get; set; }
}

