using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class MedicalPensionRepository : GenericRepository<int, MedicalPension>, IMedicalPensionRepository
    {
        private readonly ApplicationDbContext _context;
        public MedicalPensionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<MedicalPension>> CheckCaseMedicalPension(string caseNumber)
        {
            return await _context.MedicalPension
                .Where(x => x.CaseNumber == caseNumber && x.MedicalPensionStatus == MedicalPensionStatusEnum.Active)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
