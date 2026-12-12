using Microsoft.AspNetCore.Mvc;

namespace FootballTransfers;

[ApiController]
[Route("api/transfers")]
public class Controller : ControllerBase
{
    private readonly TransferService service;

    public Controller(TransferService service)
    {
        this.service = service;
    }

    [HttpPost]
    public ActionResult<TransferStatus> ProcessTransfer([FromBody] TransferRequest request)
    {
        if (request.RepresentativeId == Guid.Empty || request.PlayerId == Guid.Empty ||
            request.Price < 0 || request.Date == default)
            return BadRequest("Provide representativeId, playerId, a non-negative price and a date.");

        try
        {
            return Ok(service.ProcessTransfer(request));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}
