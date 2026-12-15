using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;
using System.Numerics;

namespace MaktabTaha.Application.Features.lifePension.Command.Delete
{
    public class DeleteLifePensionHandler : IRequestHandler<DeleteLifePensionCommand, OperationResult<bool>>
    {
        private readonly ILifePensionRepository _repository;

        public DeleteLifePensionHandler(ILifePensionRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteLifePensionCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var pension = await _repository.FirstOrDefault(x => x.Id == request.Id);
            if (pension == null) return operation.Failure("مستمری معیشتی یافت نشد");

            await _repository.Delete(pension);
            return operation.Succedded(true);
        }
    }
}
