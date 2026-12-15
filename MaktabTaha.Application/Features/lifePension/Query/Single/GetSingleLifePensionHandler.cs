using AutoMapper;
using MaktabTaha.Application.DTO_s.lifePension.Single;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.lifePension.Query.Single
{
    public class GetSingleLifePensionHandler : IRequestHandler<GetSingleLifePensionCommand, OperationResult<SingleLifePensionDTO>>
    {
        private readonly ILifePensionRepository _lifePensionRepository;
        private readonly IMapper _mapper;

        public GetSingleLifePensionHandler(ILifePensionRepository lifePensionRepository, IMapper mapper)
        {
            _lifePensionRepository = lifePensionRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<SingleLifePensionDTO>> Handle(GetSingleLifePensionCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<SingleLifePensionDTO>();
            var pension = await _lifePensionRepository.FirstOrDefault(x => x.Id == request.Id);
            if (pension == null) return operation.Failure("مستمری معیشتی یافت نشد");

            var mappedData = _mapper.Map<SingleLifePensionDTO>(pension);
            return operation.Succedded(mappedData);
        }
    }
}
