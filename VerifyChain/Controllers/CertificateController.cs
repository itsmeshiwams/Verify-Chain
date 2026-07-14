
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nethereum.Hex.HexConvertors.Extensions;
using Nethereum.Util;
using VerifyChain.Data;
using VerifyChain.DTOs;
using VerifyChain.Mapper;
using VerifyChain.Services;

namespace VerifyChain.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class CertificateController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly KhaltiPaymentService _paymentService;

        public CertificateController(AppDbContext context, IWebHostEnvironment environment,IConfiguration configuration,KhaltiPaymentService paymentService)
        {
            _context = context;
            _environment = environment;
            _configuration = configuration;
            _paymentService = paymentService;
        }

        private async Task<byte[]> ConvertIFormFileToBytesAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null.");

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }

        private byte[] ComputeSha256Hash(string rawData)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            }
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Register(RegisterCertificateDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { success = false, message = "Invalid data provided." });
            }

            try
            {
                var currentDatetime = DateTime.UtcNow;
                string uniqueString = $"{dto.BelongsToUserID}{dto.Title}{currentDatetime}";
                var sha3 = new Sha3Keccack();
                byte[] uniqueBytes = Encoding.UTF8.GetBytes(uniqueString);
                byte[] certHashBytes = sha3.CalculateHash(uniqueBytes);
                string certHashHex = "0x" + BitConverter.ToString(certHashBytes).Replace("-", "").ToLower();

                var mapper = new CertificateMapper(_environment);
                var certificate = await mapper.ToModel(dto);
                certificate.CertificateHash = certHashHex;
                certificate.IssuedAt = currentDatetime;

                var student = await _context.Users.FindAsync(dto.BelongsToUserID);
                if (student == null)
                {
                    return NotFound(new { success = false, message = "Student not found." });
                }

                long unixTimestamp = ((DateTimeOffset)currentDatetime).ToUnixTimeSeconds();
                BigInteger bigIntDate = new BigInteger(unixTimestamp);

                var blockChain = new BlockchainService(_configuration);
                string txID = await blockChain.AddCertificate(
                    certHashBytes,
                    student.Id.ToString(),
                    student.Name,
                    dto.Title,
                    bigIntDate,
                     student.PhotoCID ?? "invalid"
                );

                certificate.BlockchainTxId = txID;
                _context.Certificates.Add(certificate);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Certificate successfully registered on blockchain.",
                    certificateId = certificate.Id,
                    blockchainTxId = txID,
                    certificateHash = certHashHex
                });
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"EF Core DbUpdateException: {inner}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while registering the certificate.",
                    error = inner
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Register API: {ex.Message}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while registering the certificate.",
                    error = ex.Message
                });
            }
        }
        
        
        [HttpGet("{certificateHash}")]
        public async Task<IActionResult> VerifyCertificate(string certificateHash )
        {
            if (string.IsNullOrEmpty(certificateHash)) return BadRequest("Certificate hash is required.");
            var blockchain = new BlockchainService(_configuration);
            byte[] certHashBytes;
            try { certHashBytes = certificateHash.HexToByteArray(); }
            catch { return BadRequest("Invalid certificate hash format."); }
            if (certHashBytes.Length != 32) return BadRequest("Certificate hash must be 32 bytes.");

            try
            {
                var certificate = await blockchain.VerifyCertificateAsync(certHashBytes);
                if (!certificate.Exists) return NotFound("Certificate not found.");
                // var ticket = await _paymentService.ConsumeTicketAsync(UserId);
                var ticket = 12;

                if (ticket == null)
                    return BadRequest(new { message = "No valid ticket found" });
                return Ok(new
                {
                    certificate.StudentId,
                    certificate.StudentName,
                    certificate.Title,
                    certificate.Course,
                    IssuedAt = certificate.IssuedAt,
                    certificate.PhotoCid
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        
         [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var cert = await _context.Certificates
                .Include(c => c.User)                       
                .Include(c => c.Issuer)                     
                .Include(c => c.Marks)                       
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.UserID,
                    UserName = c.User!.Name,
                    c.IssuerId,
                    c.CertificateHash,
                    IssuerName = c.Issuer!.Name,
                    c.IssuedAt,
                    c.IsRevoked,
                    Marks = c.Marks.Select(m => new
                    {
                        m.Id,
                        m.CourseId,
                        m.Course.CreditPoint,
                        m.Course.CreditHours,
                        CourseName = m.Course!.Name,
                        m.ObtainedMarks
                    }).ToList()
                })
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (cert == null)
                return NotFound(new { success = false, message = "Certificate not found." });

            return Ok(new
            {
                success = true,
                data = cert
            });
        }

        // NEW: List / filter / paginate
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var certificates = await _context.Certificates
                .AsNoTracking()
                .Include(c => c.User)                       
                .Include(c => c.Issuer)                     
                .Include(c => c.Marks)                       
                .OrderByDescending(c => c.IssuedAt)          
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.UserID,
                    UserName = c.User!.Name,
                    c.IssuerId,
                    IssuerName = c.Issuer!.Name,
                    c.IssuedAt,
                    c.IsRevoked,
                    Marks = c.Marks.Select(m => new
                    {
                        m.Id,
                        m.CourseId,
                        m.Course.CreditPoint,
                        m.Course.CreditHours,
                        CourseName = m.Course!.Name,
                        m.ObtainedMarks
                    }).ToList()
                })
                .ToListAsync();

            return Ok(new
            {
                success = true,
                total = certificates.Count,
                items = certificates
            });
        }


        // NEW: Get all certificates for a specific user
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId, CancellationToken ct)
        {
            var certs = await _context.Certificates
                .AsNoTracking()
                .Where(c => c.UserID == userId)
                .OrderByDescending(c => c.IssuedAt)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.IssuedAt,
                    c.CertificateHash,
                    c.BlockchainTxId,
                    c.IsRevoked
                })
                .ToListAsync(ct);

            return Ok(new
            {
                success = true,
                count = certs.Count,
                items = certs
            });
        }

        // NEW: Update (limited mutable fields)
        [HttpPatch]
        public async Task<IActionResult> Update([FromBody] UpdateCertificateDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid payload.", errors = ModelState });

            var cert = await _context.Certificates.FirstOrDefaultAsync(c => c.Id == dto.Id, ct);
            if (cert == null)
                return NotFound(new { success = false, message = "Certificate not found." });

            if (cert.IsRevoked)
                return BadRequest(new { success = false, message = "Cannot update a revoked certificate." });

            bool changed = false;
            if (!string.IsNullOrWhiteSpace(dto.Title) && dto.Title != cert.Title)
            {
                cert.Title = dto.Title;
                changed = true;
            }
            if (!string.IsNullOrWhiteSpace(dto.CertificateUrl) && dto.CertificateUrl != cert.CertificateUrl)
            {
                cert.CertificateUrl = dto.CertificateUrl;
                changed = true;
            }

            if (!changed)
                return Ok(new { success = true, message = "No changes detected." });

            await _context.SaveChangesAsync(ct);
            return Ok(new { success = true, message = "Certificate updated." });
        }

        // NEW: Revoke certificate
        [HttpPost]
        public async Task<IActionResult> Revoke([FromBody] RevokeCertificateDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid payload.", errors = ModelState });

            var cert = await _context.Certificates.FirstOrDefaultAsync(c => c.Id == dto.Id, ct);
            if (cert == null)
                return NotFound(new { success = false, message = "Certificate not found." });

            if (cert.IsRevoked)
                return BadRequest(new { success = false, message = "Certificate already revoked." });

            cert.IsRevoked = true;
            await _context.SaveChangesAsync(ct);

            // If you want to emit a blockchain revoke transaction, add here
            return Ok(new { success = true, message = "Certificate revoked." });
        }

        // NEW: Delete (hard delete) - restrict / authorize appropriately in production
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var cert = await _context.Certificates.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (cert == null)
                return NotFound(new { success = false, message = "Certificate not found." });

            _context.Certificates.Remove(cert);
            await _context.SaveChangesAsync(ct);

            return Ok(new { success = true, message = "Certificate deleted." });
        }
        


        
    }
    
    
}
