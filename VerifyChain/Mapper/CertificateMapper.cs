using VerifyChain.DTOs;
using VerifyChain.Helper;
using VerifyChain.Models.Certificates;

namespace VerifyChain.Mapper
{
    public class CertificateMapper
    {
        private readonly IWebHostEnvironment _environment;
        public CertificateMapper(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<Certificate> ToModel(RegisterCertificateDTO dto)
        {
            var certificate = new Certificate
            {
                Title = dto.Title,
                UserID = dto.BelongsToUserID,
                IssuerId = dto.IssuerId,
                Marks = dto.Marks.Select(x=> new Marks
                {
                    CourseId = x.CourseId,
                    ObtainedMarks = x.ObtainedMarks
                }).ToList()
                
            };
            return certificate;
        }
    }
}
