using MaktabTaha.Application.Features.medicalPension.Command.Delete;
using MaktabTaha.Application.Features.medicalPension.Command.Update;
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
    }
}
