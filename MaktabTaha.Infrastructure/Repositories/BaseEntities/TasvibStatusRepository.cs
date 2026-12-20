using MaktabTaha.Application.Interfaces.Repositories.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories.BaseEntities
{
    public class TasvibStatusRepository : GenericRepository<int, TasvibStatus>, ITasvibStatusRepository
    {
        private readonly ApplicationDbContext _context;
        public TasvibStatusRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
