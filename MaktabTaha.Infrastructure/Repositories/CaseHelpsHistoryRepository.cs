using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class CaseHelpsHistoryRepository : GenericRepository<int, CaseHelpsHistory>, ICaseHelpsHistoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CaseHelpsHistoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
