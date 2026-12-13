using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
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
    }
}
