using AttMngr.Web.Services;
using AttMngr.Web.Services.Queue;
using Microsoft.AspNetCore.Mvc;

namespace AttMngr.Web.Controllers.Api;

[ApiController]
[Route("iclock")]
public class IclockController(
    IDeviceService deviceService,
    IAdmsIngestionService admsIngestionService,
    ICommandQueueService commandQueueService,
    ILogger<IclockController> logger) : ControllerBase
{
    [HttpGet("getrequest")]
    public async Task<IActionResult> GetRequest([FromQuery(Name = "SN")] string? serialNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            return BadRequest("SN is required");
        }

        try
        {
            var metadata = ToMetadata(Request.Query.ToDictionary(k => k.Key, v => v.Value.ToString()));
            await deviceService.TouchDeviceAsync(
                serialNumber,
                "getrequest",
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                metadata,
                null,
                cancellationToken);

            var cmd = await commandQueueService.DequeueNextPendingCommandAsync(serialNumber, cancellationToken);
            return Content(cmd?.CommandText ?? "OK", "text/plain");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed handling getrequest for SN {SerialNumber}", serialNumber);
            return StatusCode(StatusCodes.Status500InternalServerError, "ERROR");
        }
    }

    [HttpPost("cdata")]
    public async Task<IActionResult> Cdata([FromQuery(Name = "SN")] string? serialNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            return BadRequest("SN is required");
        }

        try
        {
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync(cancellationToken);
            var metadata = ToMetadata(Request.Query.ToDictionary(k => k.Key, v => v.Value.ToString()));
            await admsIngestionService.IngestAsync(
                serialNumber,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                metadata,
                payload,
                cancellationToken);

            return Content("OK", "text/plain");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed processing cdata for SN {SerialNumber}", serialNumber);
            return StatusCode(StatusCodes.Status500InternalServerError, "ERROR");
        }
    }

    private static IDictionary<string, string?> ToMetadata(IDictionary<string, string> query)
    {
        return query.ToDictionary(k => k.Key, v => string.IsNullOrWhiteSpace(v.Value) ? null : v.Value);
    }
}
