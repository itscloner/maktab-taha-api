using MaktabTaha.Application.DTO_s.lifePension.Single;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.lifePension.Query.Single
{
    public class GetSingleLifePensionCommand : IRequest<OperationResult<SingleLifePensionDTO>>
    {
        public int Id { get; set; }
    }
}
