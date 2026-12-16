using MaktabTaha.Application.DTO_s.lifePensionPay.Create;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Create
{
    public class CreateLifePensionPayCommand : IRequest<OperationResult<bool>>
    {
        public List<CreateLifePensionPayDTO> CreateList { get; set; }
    }
}
