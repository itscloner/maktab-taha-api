using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Domain.Entites;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface ILifePensionPayRepository : IGenericRepository<int, LifePensionPay>
    {
        Task<List<LifePensionPayListDTO>> GetLifePensionPayList(LifePensionPaySearchDTO Filters);
        Task<List<LifePensionPay>> GetLifePensionPaysForNotPaid(int lifePensionId);
    }
}
