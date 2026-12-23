using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.Features.donor.Command.Delete;
using MaktabTaha.Application.Features.lifePension.Command.Update;
using MaktabTaha.Application.Features.lifePension.Query.Single;
using MaktabTaha.Application.Features.lifePensionPay.Command.Create;
using MaktabTaha.Application.Features.lifePensionPay.Command.Delete;
using MaktabTaha.Application.Features.lifePensionPay.Command.Update;
using MaktabTaha.Application.Features.lifePensionPay.Query.List;
using MaktabTaha.Application.Features.lifePensionPay.Query.Single;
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

        [HttpGet("List")]
        public async Task<IActionResult> GetLifePensionPaysForCreate([FromQuery] LifePensionPaySearchDTO filters)
        {
            return Ok(await Mediator.Send(new GetLifePensionPayListCommand { Filters = filters }));
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetSingleLifePensionPay(int id)
        {
            return Ok(await Mediator.Send(new GetSingleLifePensionPayCommand { Id = id }));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLifePensionPay(int id)
        {
            return Ok(await Mediator.Send(new DeleteLifePensionPayCommand { Id = id }));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLifePensionPay(int id, UpdateLifePensionPayCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(command));
        }

    }
}
