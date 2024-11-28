using Microsoft.AspNetCore.Mvc;
using PrinterService.Service;

namespace PrinterService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrinterServiceController : ControllerBase
{
    private readonly PrintService _printService;

    public PrinterServiceController(PrintService printService)
    {
        _printService = printService;
    }

    [HttpGet("ListPrinters")]
    public IActionResult ListNetworkPrinters()
    {
        var printers = _printService.ListNetworkPrinters();
        return Ok(printers);
    }

    [HttpPost("PrintLabel")]
    public IActionResult PrintLabel(string nroOP)
    {
        _printService.PrintLabel(nroOP);
        return Ok();
    }
}


