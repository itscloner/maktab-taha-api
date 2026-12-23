using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Update
{
    public class UpdateLifePensionPayCommand : IRequest<OperationResult<LifePensionPay>>
    {

        public int Id { get; set; }
        public int? LifePensionId { get; set; } // شماره مستمری
        public string? PayDate { get; set; }
        public string? CaseNumber { get; set; }
        public decimal? MonthlyMoneyAmount { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Stage { get; set; }

    }
}
