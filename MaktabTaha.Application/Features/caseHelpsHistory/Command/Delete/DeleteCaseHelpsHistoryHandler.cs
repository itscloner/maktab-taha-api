using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Delete
{
    public class DeleteCaseHelpsHistoryHandler : IRequestHandler<DeleteCaseHelpsHistoryCommand, OperationResult<bool>>
    {
        private readonly ICaseHelpsHistoryRepository _caseHelpsHistoryRepository;
        public DeleteCaseHelpsHistoryHandler(ICaseHelpsHistoryRepository caseHelpsHistoryRepository)
        {
            _caseHelpsHistoryRepository = caseHelpsHistoryRepository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteCaseHelpsHistoryCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();

            var caseHistory = await _caseHelpsHistoryRepository.FirstOrDefault(x => x.Id == request.Id);
            if (caseHistory == null) return operation.Failure("سابقه کمک ها به این پرونده یافت نشد");

            caseHistory.IsDeleted = true;
            await _caseHelpsHistoryRepository.Update(caseHistory);

            return operation.Succedded(true);
        }
    }
}
