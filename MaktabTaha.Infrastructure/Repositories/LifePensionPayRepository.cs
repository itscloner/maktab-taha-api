using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class LifePensionPayRepository : GenericRepository<int, LifePensionPay>, ILifePensionPayRepository
    {
        private readonly ApplicationDbContext _context;
        public LifePensionPayRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<LifePensionPayListDTO>> GetLifePensionPayList(LifePensionPaySearchDTO Filters)
        {
            var query = _context.LifePension
                .Where(x => x.LivePensionStatus == LifePensionStatusEnum.Active)
                .AsNoTracking();

            if (Filters.CaseNumberFrom != null)
            {
                query = query.Where(x => x.CaseNumber != null &&
                                    Convert.ToInt32(x.CaseNumber) >= Filters.CaseNumberFrom);
            }

            if (Filters.CaseNumberTo != null)
            {
                query = query.Where(x => x.CaseNumber != null &&
                                    Filters.CaseNumberTo >= Convert.ToInt32(x.CaseNumber));
            }

            if (Filters.Year != null)
            {
                query = query.Where(x => x.StartDate.Year != null &&
                                    x.StartDate.Year == Filters.Year);
            }

            if (Filters.Month != null)
            {
                query = query.Where(x => x.StartDate.Month != null &&
                                    x.StartDate.Month == Filters.Month);
            }

            return await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    LifePension = x,
                    Supervisor = x.Case.CasePersons
                                                .Where(x => x.RelationId == 1)
                                                .Select(x => x.Person)
                                                .SingleOrDefault()
                })
                .Select(x => new LifePensionPayListDTO
                {
                    CaseNumber = x.LifePension.CaseNumber,
                    SupervisorFirstName = x.Supervisor.FirstName,
                    SupervisorLastName = x.Supervisor.LastName,
                    SupervisorFullName = x.Supervisor.FirstName + " " + x.Supervisor.LastName,
                    Money = x.LifePension.MonthlyMoneyAmount,
                    Year = x.LifePension.StartDate.Year,
                    Month = x.LifePension.StartDate.Month,
                    Stage = x.LifePension.StartDate.Year * 100 + x.LifePension.StartDate.Month

                }).ToListAsync();
        }

        public async Task<List<LifePensionPay>> GetLifePensionPaysForNotPaid(int lifePensionId)
        {
            return await _context.LifePensionPay.Where(x => x.LifePensionId == lifePensionId).ToListAsync();
        }
    }
}
