using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Delete
{
    public class DeleteLifePensionPayCommand : IRequest<OperationResult<bool>>
    {
        public int Id { get; set; }
    }
}
