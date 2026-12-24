using MaktabTaha.Application.DTO_s.medicalPension.List;
using MaktabTaha.Application.DTO_s.medicalPension.Search;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Query.List
{
    public class GetSearchMedicalPensionListCommand : IRequest<OperationResult<List<ListMedicalPensionDTO>>>
    {
        public SearchMedicalPensionDTO Filters { get; set; }
    }
}
