using MaktabTaha.Application.DTO_s.medicalPension.Single;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Query.Single
{
    public class GetSingleMedicalPensionCommand : IRequest<OperationResult<SingleMedicalPensionDTO>>
    {
        public int Id { get; set; }
    }
}
