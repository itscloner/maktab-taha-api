using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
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



            var stage = $"{Filters.Year:0000}/{Filters.Month:00}";

            query = query.Where(x =>
                string.Compare(x.StartDate.Substring(0, 7), stage) <= 0 &&
                string.Compare(x.FinishDate.Substring(0, 7), stage) >= 0
            );
        

            return query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    LifePension = x,
                    Supervisor = x.Case.CasePersons
                        .Where(p => p.RelationId == 1)
                        .Select(p => p.Person)
                        .SingleOrDefault()
                })
                .AsEnumerable()
                .Select(x =>
                {

                    return new LifePensionPayListDTO
                    {
                        CaseNumber = x.LifePension.CaseNumber,
                        SupervisorFirstName = x.Supervisor.FirstName,
                        SupervisorLastName = x.Supervisor.LastName,
                        SupervisorFullName = x.Supervisor.FirstName + " " + x.Supervisor.LastName,
                        Money = x.LifePension.MonthlyMoneyAmount,
                        Year = Filters.Year,
                        Month = Filters.Month,
                        Stage = Filters.Year * 100 + Filters.Month
                    };
                })
                .ToList();
        }

        public async Task<List<LifePensionPay>> GetLifePensionPaysForNotPaid(int lifePensionId)
        {
            return await _context.LifePensionPay.Where(x => x.LifePensionId == lifePensionId).ToListAsync();
        }
    }
}
