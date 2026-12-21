using MaktabTaha.Application.DTO_s.tasvib.ListCaseOfTasvib;
using MaktabTaha.Application.DTO_s.tasvib.Search;
using MaktabTaha.Application.DTO_s.tasvib.TasvibDetails;
using MaktabTaha.Domain.Entites;
using System.Linq.Expressions;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface ITasvibRepository : IGenericRepository<int, Tasvib>
    {
        Task<Tasvib> FirstOrDefaultWith(Expression<Func<Tasvib, bool>> expression);
        Task<List<ListCaseOfTasvibDTO>> SearchCaseOfTasvibList(SearchCaseOfTasvibDTO filters);
        Task<TasvibDetailsDTO> GetTasvibDetails(int id);
    }
}
