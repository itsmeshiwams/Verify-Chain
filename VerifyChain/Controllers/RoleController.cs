using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VerifyChain.Data;
using VerifyChain.DTOs;
using VerifyChain.Models.Auth;

namespace VerifyChain.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class RoleController : Controller
{
    private readonly AppDbContext _context;


    public RoleController(AppDbContext db)
    {
        _context = db;
    }

    [HttpPost]
    public async Task<IActionResult> AddRoles([FromBody] RoleNameDto dto)
    {
        if (dto.RoleName == null)
        {
            return BadRequest(new { success = false, message = "Invalid Data" });
        }
        try
        {
            var result = await _context.Roles.AddAsync(new Roles { Name = dto.RoleName });
            await _context.SaveChangesAsync();
            return Ok(new
            {
                success = true,
                message = "Role added Successfully",
                role= result.Entity
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    [HttpPut]
    public async Task<IActionResult> EditRoles([FromBody] RoleDTO dto)
    {
        if (dto == null)
        {
            return BadRequest(new { success = false, message = "Invalid Data" });
        }
        try
        {
            var roleInstance = _context.Roles.First(x=> x.Id == dto.RoleId);
            if (roleInstance == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Role not found."
                });
            }
            else
            {
                roleInstance.Name = dto.RoleName;
            }
            await _context.SaveChangesAsync();
            return Ok(new
            {
                success = true,
                message = "Role updated Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> RoleDelete([FromBody] RoleIdDTO dto)
    {
        if (dto == null)
        { return BadRequest(new { success = false, message = "Invalid Data" }); }

        try
        {
            var roleInstance = _context.Roles.First(x => x.Id == dto.RoleId);
            if (roleInstance == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Role not found."
                });
            }
            else
            {
                _context.Roles.Remove(roleInstance);
            }
            await _context.SaveChangesAsync();
            return Ok(new
            {
                success = true,
                message = "Role deleted Successfully"
            });
        }catch(Exception ex)
        {
            return BadRequest(new
            {
                success = true,
                message = ex.Message
            });
        }
    }


    [HttpGet]
    public IActionResult ListRoles()
    {
        var data =  _context.Roles.ToList();
        return Ok(new { success = true,data = data });
    }
    
}