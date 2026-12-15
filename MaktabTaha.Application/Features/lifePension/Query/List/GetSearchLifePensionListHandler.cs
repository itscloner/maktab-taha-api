using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.lifePension.Query.List
{
    public class GetSearchLifePensionListHandler : IRequestHandler<GetSearchLifePensionListCommand, OperationResult<List<LifePensionListDTO>>>
    {
        private readonly ILifePensionRepository _repository;

        public GetSearchLifePensionListHandler(ILifePensionRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<List<LifePensionListDTO>>> Handle(GetSearchLifePensionListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<LifePensionListDTO>>();
            var pensions = await _repository.GetLifePensionList(request.Filters);
            if (pensions.Count == 0) return operation.Succedded(pensions, "هیچ مستمری معیشتی فعال برای این پرونده وجود ندارد");

            return operation.Succedded(pensions);
        }
    }
}
