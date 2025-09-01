using Application.Dtos.WebHook;
using Microsoft.AspNetCore.Mvc;

namespace FirstLineOperator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ZammadController : ControllerBase
    {
        private readonly ILogger<ZammadController> _logger;

        public ZammadController(ILogger<ZammadController> logger)
        {
            _logger = logger;
        }

        [HttpPost("processData")]
        public async Task<IActionResult> ProcessData([FromBody] WebHookDto data)
        {
            _logger.LogInformation(data.ToString());

            return Ok(new
            {
                success = true
            });
        }
    }
}
