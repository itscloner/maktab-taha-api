using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePension.Search;
using MaktabTaha.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface ILifePensionRepository : IGenericRepository<int, LifePension>
    {
        Task<List<LifePension>> CheckCaseLifePension(string caseNumber);
        Task<List<LifePensionListDTO>> GetLifePensionList(SearchLifePensionDTO Filters);
    }
}
