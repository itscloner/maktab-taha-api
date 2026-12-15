using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.lifePension.Command.Update
{
    public class UpdateLifePensionHandler : IRequestHandler<UpdateLifePensionCommand, OperationResult<LifePension>>
    {
        private readonly ILifePensionRepository _lifePensionRepository;
        private readonly IMapper _mapper;

        public UpdateLifePensionHandler(ILifePensionRepository lifePensionRepository, IMapper mapper)
        {
            _lifePensionRepository = lifePensionRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<LifePension>> Handle(UpdateLifePensionCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<LifePension>();
            var pension = await _lifePensionRepository.FirstOrDefault(x => x.Id == request.Id);
            if (pension == null) return operation.Failure("مستمری معیشتی یافت نشد");

            _mapper.Map(request, pension);
            await _lifePensionRepository.Update(pension);
            return operation.Succedded(pension);
        }
    }
}
