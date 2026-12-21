using MaktabTaha.Application.DTO_s.lifePension.List;
using MaktabTaha.Application.DTO_s.lifePension.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using System.Security;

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

        public async Task<List<LifePensionListDTO>> GetLifePensionList(SearchLifePensionDTO Filters)
        {
            var query = _context.LifePension
                .Where(x => x.IsActive == true)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Filters.CaseNumber))
            {
                var caseNumber = Filters.CaseNumber.Trim();
                query = query.Where(x => x.CaseNumber != null &&
                                    x.CaseNumber.Contains(caseNumber));
            }

            if (Filters.LifePensionStatusEnum.HasValue)
            {
                query = query.Where(x => x.LivePensionStatus != null &&
                                    x.LivePensionStatus == Filters.LifePensionStatusEnum.Value);
            }


            if (!string.IsNullOrWhiteSpace(Filters.StartDate))
            {
                var startDate = PersianDateHelper.Normalize(Filters.StartDate);

                query = query.Where(x =>
                    PersianDateHelper.Compare(x.StartDate, startDate) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(Filters.FinishDate))
            {
                var finishDate = PersianDateHelper.Normalize(Filters.FinishDate);

                query = query.Where(x =>
                    PersianDateHelper.Compare(x.FinishDate, finishDate) <= 0);
            }

            //if (Filters.FinishDate.HasValue)
            //{
            //    var finishDate = Filters.FinishDate.Value.Date.AddDays(1);

            //    query = query.Where(x =>
            //        x.FinishDate <= finishDate);
            //}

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
                .Select(x => new LifePensionListDTO
                {
                    CaseNumber = x.LifePension.CaseNumber,
                    SupervisorFirstName = x.Supervisor.FirstName,
                    SupervisorLastName = x.Supervisor.LastName,
                    SupervisorFullName = x.Supervisor.FirstName + " " + x.Supervisor.LastName,
                    PensionMoney = x.LifePension.MonthlyMoneyAmount,
                    TasvibDate = x.LifePension.TasvibDate,
                    StartDate = x.LifePension.StartDate,
                    FinishDate = x.LifePension.FinishDate

                }).ToListAsync();
        }
    }
}
