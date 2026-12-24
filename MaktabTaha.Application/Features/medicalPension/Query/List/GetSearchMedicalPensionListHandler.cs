using MaktabTaha.Application.DTO_s.medicalPension.List;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Query.List
{
    public class GetSearchMedicalPensionListHandler : IRequestHandler<GetSearchMedicalPensionListCommand, OperationResult<List<ListMedicalPensionDTO>>>
    {
        private readonly IMedicalPensionRepository _medicalPensionRepository;

        public GetSearchMedicalPensionListHandler(IMedicalPensionRepository medicalPensionRepository)
        {
            _medicalPensionRepository = medicalPensionRepository;
        }

        public async Task<OperationResult<List<ListMedicalPensionDTO>>> Handle(GetSearchMedicalPensionListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<ListMedicalPensionDTO>>();

            var medical = await _medicalPensionRepository.GetMedicalPensionList(request.Filters);
            if (medical.Count == 0) return operation.Succedded(medical, "هیچ مستمری معیشتی فعال برای این پرونده وجود ندارد");

            
            return operation.Succedded(medical);
        }
    }
}
