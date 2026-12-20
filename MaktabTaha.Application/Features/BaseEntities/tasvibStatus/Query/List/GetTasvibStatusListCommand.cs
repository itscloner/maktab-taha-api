using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites.BaseEntities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Features.baseEntities.tasvibStatus.Query.List
{
    public class GetTasvibStatusListCommand : IRequest<OperationResult<List<TasvibStatus>>>
    {
    }
}
