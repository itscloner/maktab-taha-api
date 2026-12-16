using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.Features.lifePensionPay.Command.Create;
using MaktabTaha.Application.Features.lifePensionPay.Query.List;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LifePensionPayController : BaseApiController
    {
        [HttpPost]
        public async Task<IActionResult> CreateLifePension(CreateLifePensionPayCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> GetLifePensionPaysForCreate([FromQuery] LifePensionPaySearchDTO filters)
        {
            return Ok(await Mediator.Send(new GetLifePensionPayListCommand { Filters = filters }));
        }
    }
}
