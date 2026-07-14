using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VerifyChain.Data;
using VerifyChain.Dtos;
using VerifyChain.Mapper;
using VerifyChain.Models.Certificates;

namespace VerifyChain.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class InstitutionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<InstitutionsController> _logger;

        public InstitutionsController(AppDbContext db, ILogger<InstitutionsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // Unified error object (no ApiResponse wrapper class)
        private IActionResult NotFoundError(string message) =>
            NotFound(new { success = false, error = message });

        private IActionResult BadRequestError(string message) =>
            BadRequest(new { success = false, error = message });


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _db.Institutions
                .AsNoTracking()
                
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet]
        public IActionResult GetInstitutionTypes()
        {
            var types = Enum.GetValues(typeof(InstitutionType))
                .Cast<InstitutionType>()
                .Select(e => new
                {
                    Id = (int)e,
                    Name = e.GetType()
                        .GetMember(e.ToString())
                        .First()
                        .GetCustomAttribute<DisplayAttribute>()?.Name ?? e.ToString()
                })
                .ToList();

            return Ok(types);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstitutionCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var shortCode = dto.ShortCode?.Trim().ToUpperInvariant();
            var exists = await _db.Institutions.AnyAsync(i => i.ShortCode == shortCode);
            if (exists)
            {
                return BadRequest(new { message = "ShortCode already exists." });
            }

            var entity = dto.ToEntity();
            entity.CreatedAt = DateTime.UtcNow;

            _db.Institutions.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new { success=true,message="Institution Added Successfully"}); 
        }



        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] InstitutionUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var firstErr = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Invalid data.";
                return BadRequestError(firstErr);
            }

            var entity = await _db.Institutions.FirstOrDefaultAsync(i => i.Id == id);
            if (entity == null)
                return NotFoundError("Institution not found.");

            var shortCode = dto.ShortCode.Trim().ToUpperInvariant();
            var exists = await _db.Institutions.AnyAsync(i => i.ShortCode == shortCode && i.Id != id);
            if (exists)
                return BadRequestError("ShortCode already exists.");

            entity.ApplyUpdate(dto);
            entity.ShortCode = shortCode;

            await _db.SaveChangesAsync();

            return Ok(new { success = true, message = "Institution Updated Successfully" });
        }
        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Institutions.FirstOrDefaultAsync(i => i.Id == id);
            if (entity == null)
                return NotFoundError("Institution not found.");
            _db.Institutions.Remove(entity);
            await _db.SaveChangesAsync();
            return new JsonResult(new {success=true,message="Institution Deleted Successfully"});
        }
        
    }
}