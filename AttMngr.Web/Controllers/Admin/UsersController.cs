using AttMngr.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Controllers.Admin;

public class UsersController(AppDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await db.Users
            .Include(u => u.BiometricTemplates)
            .OrderBy(u => u.Pin)
            .ToListAsync(cancellationToken);
        return View(users);
    }
}
