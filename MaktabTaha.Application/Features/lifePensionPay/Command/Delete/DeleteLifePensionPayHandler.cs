using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Delete
{
    public class DeleteLifePensionPayHandler : IRequestHandler<DeleteLifePensionPayCommand, OperationResult<bool>>
    {
        private readonly ILifePensionPayRepository _repository;

        public DeleteLifePensionPayHandler(ILifePensionPayRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteLifePensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var pensionPay = await _repository.FirstOrDefault(x => x.Id == request.Id);
            if (pensionPay == null) return operation.Failure("پرداخت مستمری معیشتی یافت نشد");

            await _repository.Delete(pensionPay);
            return operation.Succedded(true);

        }
    }
}
