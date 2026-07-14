using Microsoft.AspNetCore.Mvc;
using VerifyChain.Data;

namespace VerifyChain.Controllers;
[ApiController]
[Route("[controller]/[action]")]
public class DashboardController : Controller
{
    private AppDbContext _context;
    // GET
    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public JsonResult Get(int user_id)
    {
        // Find user
        var user = _context.Users.FirstOrDefault(x => x.Id == user_id);

        if (user == null)
        {
            return new JsonResult(new { success = false, message = "User not found" });
        }

        // Get all tickets for the user (newest first)
        var tickets = _context.Ticket
            .Where(t => t.UserId == user_id)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.TicketId,
                t.Amount,
                t.AllowedVerifications,
                t.UsedVerifications,
                RemainingVerifications = t.AllowedVerifications - t.UsedVerifications,
                t.Status,
                t.PaymentRefId,
                t.CreatedAt,
                t.ExpiresAt
            })
            .ToList();

        // Build response
        var data = new
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            IsActive = user.IsActive,
            PhotoCID = user.PhotoCID,
            TicketStats = new
            {
                TotalTickets = tickets.Count,
                TotalAmountSpent = tickets.Sum(t => t.Amount),
                TotalAllowedVerifications = tickets.Sum(t => t.AllowedVerifications),
                TotalUsedVerifications = tickets.Sum(t => t.UsedVerifications),
                TotalRemainingVerifications = tickets.Sum(t => t.AllowedVerifications - t.UsedVerifications)
            },
            Tickets = tickets
        };

        return new JsonResult(new { success = true, data });
    }

}