using MaktabTaha.Application.DTO_s.medicalPension.Search;
using MaktabTaha.Application.Features.lifePension.Query.Single;
using MaktabTaha.Application.Features.medicalPension.Command.Delete;
using MaktabTaha.Application.Features.medicalPension.Command.Update;
using MaktabTaha.Application.Features.medicalPension.Query.List;
using MaktabTaha.Application.Features.medicalPension.Query.Single;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalPensionController : BaseApiController
    {

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicalPension(int id, UpdateMedicalPensionCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicalPension(int id)
        {
            return Ok(await Mediator.Send(new DeleteMedicalPensionCommand { Id = id }));
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetAllMedicalPensions([FromQuery] SearchMedicalPensionDTO filters)
        {
            return Ok(await Mediator.Send(new GetSearchMedicalPensionListCommand { Filters = filters }));
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetSingleMedicalPension(int id)
        {
            return Ok(await Mediator.Send(new GetSingleMedicalPensionCommand { Id = id }));
        }

    }
}
