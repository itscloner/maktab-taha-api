using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Create
{
    public class CreateCaseHelpsHistoryCommand : IRequest<OperationResult<CaseHelpsHistory>>
    {
        public string CaseNumber { get; set; }

        public int RequestTypeId { get; set; }

        public string? StartDate { get; set; }
        public string? EndDate { get; set; }

        public decimal MonthlyMoneyAmount { get; set; }
        public decimal AllMoneyAmounts { get; set; }

        public string? Description { get; set; }


    }
}
