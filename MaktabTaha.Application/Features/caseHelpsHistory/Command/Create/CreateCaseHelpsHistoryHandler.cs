using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Create
{
    public class CreateCaseHelpsHistoryHandler : IRequestHandler<CreateCaseHelpsHistoryCommand, OperationResult<CaseHelpsHistory>>
    {
        private readonly ICaseHelpsHistoryRepository _caseHelpsHistoryRepository;
        private readonly IMapper _mapper;
        public CreateCaseHelpsHistoryHandler(ICaseHelpsHistoryRepository caseHelpsHistoryRepository, IMapper mapper)
        {
            _caseHelpsHistoryRepository = caseHelpsHistoryRepository;
            _mapper = mapper;
        }


        public async Task<OperationResult<CaseHelpsHistory>> Handle(CreateCaseHelpsHistoryCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<CaseHelpsHistory>();

            var mappedData = _mapper.Map<CaseHelpsHistory>(request);
            await _caseHelpsHistoryRepository.Create(mappedData);

            return operation.Succedded(mappedData);
        }
    }
}
