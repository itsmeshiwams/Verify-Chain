using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VerifyChain.Data;
using VerifyChain.DTOs;
using VerifyChain.Mapper;          // For ToDto() / ProjectToDto()
using VerifyChain.Models.Certificates;

namespace VerifyChain.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CourseController> _logger;

        public CourseController(AppDbContext db, ILogger<CourseController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: api/course
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _db.Courses
                .AsNoTracking()
                .Select(x =>new {x.Id, x.Name,x.CreditHours,x.CreditPoint,x.Description})
                .ToListAsync();

            return Ok(items);
        }

       
        // POST: api/course
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCourseRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid input" });

            var normalizedName = request.Name.Trim();

            // Optional uniqueness check
            if (await _db.Courses.AnyAsync(c => c.Name == normalizedName))
                return BadRequest(new { success = false, message = $"A course named '{normalizedName}' already exists." });

            var entity = new Course
            {
                Name = normalizedName,
                Description =request.Description?.Trim()!,
                CreditHours = request.CreditHours,
                CreditPoint = request.CreditPoint
            };

            _db.Courses.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new { success = true, message = "Course added successfully" });
        }



        // PUT: api/course/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var entity = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null)
                return NotFound(new { message = "Course not found." });

            var normalizedName = request.Name.Trim();

            // Optional uniqueness check
            if (await _db.Courses.AnyAsync(c => c.Id != id && c.Name == normalizedName))
                return BadRequest(new { message = $"Another course named '{normalizedName}' already exists." });

            entity.Name = normalizedName;
            entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            entity.CreditHours = request.CreditHours;
            entity.CreditPoint = request.CreditPoint;
            
            await _db.SaveChangesAsync();
            return Ok(new { success = true, message = "Course Updated successfully" });
        }

        // DELETE: api/course/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null)
                return NotFound(new { message = "Course not found." });

            _db.Courses.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}