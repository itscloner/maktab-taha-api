using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Query.List
{
    public class GetLifePensionPayListHandler : IRequestHandler<GetLifePensionPayListCommand, OperationResult<List<LifePensionPayListDTO>>>
    {
        private readonly ILifePensionPayRepository _repository;

        public GetLifePensionPayListHandler(ILifePensionPayRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<List<LifePensionPayListDTO>>> Handle(GetLifePensionPayListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<LifePensionPayListDTO>>();
            if (!PersianDateHelper.IsValid($"{request.Filters.Year}/{request.Filters.Month}/01"))
                return operation.Failure("تاریخ معتبر نمیباشد");

            var lifePensions = await _repository.GetLifePensionPayList(request.Filters);

            return operation.Succedded(lifePensions);
        }
    }
}
