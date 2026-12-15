using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.lifePension.Command.Update
{
    public class UpdateLifePensionCommand : IRequest<OperationResult<LifePension>>
    {
        public int Id { get; set; }
        public DateTime? FinishDate { get; set; }
        public LifePensionStatusEnum? LivePensionStatus { get; set; }
        public string? NotActiveReason { get; set; }

    }
}
