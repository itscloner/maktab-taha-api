using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Update
{
    public class UpdateCaseHelpsHistoryCommand : IRequest<OperationResult<CaseHelpsHistory>>
    {
        public int Id { get; set; }
    }
}
