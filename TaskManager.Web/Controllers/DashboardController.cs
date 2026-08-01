using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Web.Data;
using TaskManager.Web.Models;

namespace TaskManager.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly TaskDbContext _context;

    public DashboardController(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var tasks = await _context.Tasks
            .Where(t => t.UserId == userId)
            .ToListAsync();

        var total = tasks.Count;
        var completed = tasks.Count(t => t.IsCompleted);
        var pending = total - completed;
        var rate = total > 0 ? (double)completed / total * 100 : 0;

        var model = new DashboardViewModel
        {
            TotalTasks = total,
            CompletedTasks = completed,
            PendingTasks = pending,
            CompletionRate = rate
        };

        return View(model);
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim == null) return null;
        return int.TryParse(claim.Value, out var id) ? id : null;
    }
}
