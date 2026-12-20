using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Application.Interfaces.Repositories.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities;
using MediatR;

namespace MaktabTaha.Application.Features.baseEntities.tasvibStatus.Query.List
{
    public class GetTasvibStatusListHandler : IRequestHandler<GetTasvibStatusListCommand, OperationResult<List<TasvibStatus>>>
    {
        private readonly ITasvibStatusRepository _repository;
        private readonly IMapper _mapper;

        public GetTasvibStatusListHandler(ITasvibStatusRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<List<TasvibStatus>>> Handle(GetTasvibStatusListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<TasvibStatus>>();
            var tasvibStatuses = await _repository.ListWithoutIsDeleted();

            return operation.Succedded(tasvibStatuses);
        }
    }
}
