using VerifyChain.Dtos;
using VerifyChain.Models.Certificates;

namespace VerifyChain.Mapper
{
    public static class InstitutionMapper
    {
        public static InstitutionReadDto ToReadDto(this Institution entity)
            => new InstitutionReadDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ShortCode = entity.ShortCode,
                Type = entity.Type,
                Country = entity.Country,
                IsVerified = entity.IsVerified,
                // LogoUrl = entity.LogoUrl,
                CreatedAt = entity.CreatedAt
            };

        public static InstitutionListItemDto ToListItemDto(this Institution entity)
            => new InstitutionListItemDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ShortCode = entity.ShortCode,
                Type = entity.Type,
                IsVerified = entity.IsVerified,
                CreatedAt = entity.CreatedAt
            };

        public static Institution ToEntity(this InstitutionCreateDto dto)
            => new Institution
            {
                Name = dto.Name.Trim(),
                ShortCode = dto.ShortCode.Trim().ToUpperInvariant(),
                Type = dto.Type,
                Country = dto.Country.Trim(),
                IsVerified = dto.IsVerified,
                Address = dto.Address,
                // LogoUrl = dto.LogoUrl?.Trim()
            };

        public static void ApplyUpdate(this Institution entity, InstitutionUpdateDto dto)
        {
            entity.Name = dto.Name.Trim();
            entity.ShortCode = dto.ShortCode.Trim().ToUpperInvariant();
            entity.Type = dto.Type;
            entity.Country = dto.Country?.Trim() ?? entity.Country;
            entity.IsVerified = dto.IsVerified;
            entity.Address = dto.Address;
        }
    }
}