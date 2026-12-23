using MaktabTaha.Application.DTO_s.lifePension.Search;
using MaktabTaha.Application.DTO_s.tahghigh.Search;
using MaktabTaha.Application.Features.lifePension.Command.Delete;
using MaktabTaha.Application.Features.lifePension.Command.Update;
using MaktabTaha.Application.Features.lifePension.Query.List;
using MaktabTaha.Application.Features.lifePension.Query.Single;
using MaktabTaha.Application.Features.lifePensionPay.Command.Delete;
using MaktabTaha.Application.Features.tahghigh.Query.List;
using MaktabTaha.Application.Features.tahghigh.Query.Single;
using MaktabTaha.Application.Features.tasvib.Command.Update;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LifePensionController : BaseApiController
    {
        [HttpPut("{id}")]
        public async Task<IActionResult> LifePensionTasvib(int id, UpdateLifePensionCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLifePensions([FromQuery] SearchLifePensionDTO filters)
        {
            return Ok(await Mediator.Send(new GetSearchLifePensionListCommand { Filters = filters }));
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetSingleLifePension(int id)
        {
            return Ok(await Mediator.Send(new GetSingleLifePensionCommand { Id = id }));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLifePension(int id)
        {
            return Ok(await Mediator.Send(new DeleteLifePensionCommand { Id = id }));
        }
    }
}
