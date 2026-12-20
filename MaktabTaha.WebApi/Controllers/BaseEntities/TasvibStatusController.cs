using MaktabTaha.Application.Features.baseEntities.tasvibStatus.Query.List;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers.BaseEntities
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasvibStatusController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetTasvibStatusList()
        {
            return Ok(await Mediator.Send(new GetTasvibStatusListCommand()));
        }
    }
}
