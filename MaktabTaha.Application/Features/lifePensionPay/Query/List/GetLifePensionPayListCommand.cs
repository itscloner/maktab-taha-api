using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.Helpers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Features.lifePensionPay.Query.List
{
    public class GetLifePensionPayListCommand : IRequest<OperationResult<List<LifePensionPayListDTO>>>
    {
        public LifePensionPaySearchDTO Filters { get; set; }
    }
}
