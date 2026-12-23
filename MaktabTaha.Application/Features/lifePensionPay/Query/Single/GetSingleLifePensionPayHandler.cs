using AutoMapper;
using MaktabTaha.Application.DTO_s.lifePensionPay.Single;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;
using System.Runtime.CompilerServices;

namespace MaktabTaha.Application.Features.lifePensionPay.Query.Single
{
    public class GetSingleLifePensionPayHandler : IRequestHandler<GetSingleLifePensionPayCommand, OperationResult<LifePensionPaySingleDTO>>
    {
        private readonly ILifePensionPayRepository _lifePensionPayRepository;
        private readonly IMapper _mapper;

        public GetSingleLifePensionPayHandler(ILifePensionPayRepository lifePensionPayRepository, IMapper mapper)
        {
            _lifePensionPayRepository = lifePensionPayRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<LifePensionPaySingleDTO>> Handle(GetSingleLifePensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<LifePensionPaySingleDTO>();
            var lifePensionPay = await _lifePensionPayRepository.FirstOrDefault(x => x.Id == request.Id);
            if (lifePensionPay == null) return operation.Failure("پرداخت مستمری معیشتی یافت نشد");

            var mappedData = _mapper.Map<LifePensionPaySingleDTO>(lifePensionPay);
            return operation.Succedded(mappedData);
        }
    }
}
