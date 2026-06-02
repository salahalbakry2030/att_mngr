using AttMngr.Web.Data;
using AttMngr.Web.Services.Queue;
using AttMngr.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Controllers.Admin;

public class DevicesController(
    AppDbContext db,
    ICommandQueueService commandQueueService,
    ILogger<DevicesController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var devices = await db.Devices
            .OrderByDescending(d => d.LastSeenUtc)
            .ToListAsync(cancellationToken);
        return View(devices);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var device = await db.Devices
            .Include(d => d.Options)
            .Include(d => d.Commands.OrderByDescending(c => c.QueuedAtUtc).Take(20))
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        if (device is null)
        {
            return NotFound();
        }

        var users = await db.Users.OrderBy(u => u.Pin).ToListAsync(cancellationToken);
        return View(new DeviceDetailsViewModel
        {
            Device = device,
            Users = users
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TransferUser(int deviceId, int userId, CancellationToken cancellationToken)
    {
        try
        {
            await commandQueueService.QueueUserTransferAsync(deviceId, userId, cancellationToken);
            TempData["Success"] = "تمت إضافة أوامر النقل إلى قائمة الانتظار.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed queueing transfer from admin UI");
            TempData["Error"] = "فشل نقل المستخدم. تحقق من السجلات.";
        }

        return RedirectToAction(nameof(Details), new { id = deviceId });
    }
}
