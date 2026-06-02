using AttMngr.Web.Models.DTOs;
using AttMngr.Web.Services.Queue;
using Microsoft.AspNetCore.Mvc;

namespace AttMngr.Web.Controllers.Api;

[ApiController]
[Route("api/devices")]
public class DevicesApiController(ICommandQueueService commandQueueService, ILogger<DevicesApiController> logger) : ControllerBase
{
    [HttpPost("{deviceId:int}/transfer-user")]
    public async Task<IActionResult> TransferUser(int deviceId, [FromBody] TransferUserRequest request, CancellationToken cancellationToken)
    {
        if (request.UserId <= 0)
        {
            return BadRequest("Valid userId is required");
        }

        try
        {
            await commandQueueService.QueueUserTransferAsync(deviceId, request.UserId, cancellationToken);
            return Ok(new { message = "User transfer queued", deviceId, request.UserId });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed queueing transfer for device {DeviceId}, user {UserId}", deviceId, request.UserId);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error" });
        }
    }
}
