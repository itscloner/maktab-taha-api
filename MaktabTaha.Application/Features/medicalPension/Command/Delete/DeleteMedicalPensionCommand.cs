using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Command.Delete
{
    public class DeleteMedicalPensionCommand : IRequest<OperationResult<bool>>
    {
        public int Id { get; set; }
    }
}
