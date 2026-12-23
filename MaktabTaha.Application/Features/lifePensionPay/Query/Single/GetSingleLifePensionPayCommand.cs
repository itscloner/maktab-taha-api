using MaktabTaha.Application.DTO_s.lifePensionPay.Single;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Query.Single
{
    public class GetSingleLifePensionPayCommand : IRequest<OperationResult<LifePensionPaySingleDTO>>
    {
        public int Id { get; set; }
    }
}
