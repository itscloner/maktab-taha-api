using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class LifePensionRepository : GenericRepository<int, LifePension>, ILifePensionRepository
    {
        private readonly ApplicationDbContext _context;
        public LifePensionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<LifePension>> CheckCaseLifePension(string caseNumber)
        {
            return await _context.LifePension
                .Where(x => x.CaseNumber == caseNumber && x.LivePensionStatus == LifePensionStatusEnum.Active)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
