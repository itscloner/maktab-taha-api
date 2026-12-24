using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePension.Search;
using MaktabTaha.Application.DTO_s.medicalPension.List;
using MaktabTaha.Application.DTO_s.medicalPension.Search;
using MaktabTaha.Domain.Entites;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface IMedicalPensionRepository : IGenericRepository<int, MedicalPension>
    {
        Task<List<MedicalPension>> CheckCaseMedicalPension(string caseNumber);
        Task<List<ListMedicalPensionDTO>> GetMedicalPensionList(SearchMedicalPensionDTO Filters);


    }
}
