using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePension.Search;
using MaktabTaha.Application.Helpers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Features.lifePension.Query.List
{
    public class GetSearchLifePensionListCommand : IRequest<OperationResult<List<LifePensionListDTO>>>
    {
        public SearchLifePensionDTO Filters { get; set; }
    }
}
