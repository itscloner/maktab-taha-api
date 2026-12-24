using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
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
    }
}
