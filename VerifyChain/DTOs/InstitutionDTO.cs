using System;
using System.ComponentModel.DataAnnotations;
using VerifyChain.Models.Certificates;

namespace VerifyChain.Dtos
{
    // DTO used for creating a new Institution
    public class InstitutionCreateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(20)]
        public string ShortCode { get; set; } = null!;

        [Required]
        public InstitutionType Type { get; set; }

        [MaxLength(100)]
        public string Country { get; set; } = "Nepal";

        public bool IsVerified { get; set; } = true;
        public string? Address { get; set; } 
    }

    // DTO used for full updates (PUT)
    public class InstitutionUpdateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(20)]
        public string ShortCode { get; set; } = null!;

        [Required]
        public InstitutionType Type { get; set; }

        [MaxLength(100)]
        public string Country { get; set; } = "Nepal";

        public bool IsVerified { get; set; }
        
        public string? Address { get; set; } 
    }

    // DTO returned for detailed (single) fetch
    public class InstitutionReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
        public InstitutionType Type { get; set; }
        public string Country { get; set; } = null!;
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // DTO for list endpoints (lighter)
    public class InstitutionListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
        public InstitutionType Type { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}