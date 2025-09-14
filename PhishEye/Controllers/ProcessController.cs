using Microsoft.AspNetCore.Mvc;
using PhishEye.Model;
using PhishEye.Services;

namespace PhishEye.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProcessController : ControllerBase
{
    // private readonly ProcessService _processService;

    // public ProcessController(ProcessService processService)
    // {
    //     _processService = processService;
    // }
    [HttpPost("process")]
    public IActionResult ProcessData([FromBody] RequestDto request)
    {
        // Example operation
        var _processService = new ProcessService();
        var response = _processService.ProcessRequest(request);

        if(response == null || response.IsSuccessful == false)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }
}
