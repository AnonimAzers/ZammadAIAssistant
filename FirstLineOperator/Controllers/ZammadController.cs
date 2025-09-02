using Application.Dtos.WebHook;
using Application.Interfaces;
using AutoMapper;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstLineOperator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZammadController : ControllerBase
    {
        private readonly ILogger<ZammadController> _logger;
        private readonly IAssistantService _assistantService;
        private readonly IZammadAPIService _zammadAPIService;
        private readonly IMapper _mapper;

        public ZammadController(
            ILogger<ZammadController> logger, 
            IAssistantService assistantService, 
            IZammadAPIService zammadAPIService,
            IMapper mapper)
        {
            _logger = logger;
            _assistantService = assistantService;
            _zammadAPIService = zammadAPIService;
            _mapper = mapper;
        }

        [HttpPost("process_article")]
        public async Task<IActionResult> ProcessData([FromBody] WebHookDto data)
        {
            _logger.LogInformation(data.ToString());

            var answer = await _assistantService.GetAnswerAsync(
                new List<Article> { _mapper.Map<Article>(data.Article) }
                );

            await _zammadAPIService.SendMessageToTicketAsync(_mapper.Map<Article>(data.Article), answer);


            return Ok(new
            {
                success = true
            });
        }
    }
}
