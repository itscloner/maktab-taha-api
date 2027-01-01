using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Delete
{
    public class DeleteCaseHelpsHistoryCommand : IRequest<OperationResult<bool>>
    {
        public int Id { get; set; }
    }
}
