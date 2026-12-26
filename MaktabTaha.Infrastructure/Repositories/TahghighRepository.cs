using MaktabTaha.Application.DTO_s.tahghigh.List;
using MaktabTaha.Application.DTO_s.tahghigh.Search;
using MaktabTaha.Application.DTO_s.tahghigh.Single;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class TahghighRepository : GenericRepository<int, Tahghigh>, ITahghighRepository
    {
        private readonly ApplicationDbContext _context;
        public TahghighRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Tahghigh> FirstOrDefaultWith(string caseNumber)
        {
            return await _context.Tahghigh
                .Include(x => x.Moshavereh)
                .ThenInclude(x => x.Case)
                .FirstOrDefaultAsync(x => x.CaseNumber == caseNumber);
        }

        public async Task<List<TahghighListDTO>> GetAllTahghighList(SearchTahghighDTO filters)
        {
            var query = _context.Tahghigh
                .AsNoTracking()
                .Where(x => x.Moshavereh.Case.CaseStageId == 3);

            if (!string.IsNullOrWhiteSpace(filters.CaseNumber))
            {
                var caseNumber = filters.CaseNumber.Trim();
                query = query.Where(x => x.CaseNumber != null &&
                                    x.CaseNumber.Contains(caseNumber));
            }

            if (!string.IsNullOrWhiteSpace(filters.SupervisorFirstName))
            {
                var firstName = filters.SupervisorFirstName.Trim();
                query = query.Where(x => x.Moshavereh.Case.CasePersons
                                                .Any(x => x.RelationId == 1 &&
                                                     x.Person.FirstName != null &&
                                                     x.Person.FirstName.Contains(firstName)));

            }

            if (!string.IsNullOrWhiteSpace(filters.SupervisorLastName))
            {
                var lastName = filters.SupervisorLastName.Trim();
                query = query.Where(x => x.Moshavereh.Case.CasePersons
                                                .Any(x => x.RelationId == 1 &&
                                                     x.Person.LastName != null &&
                                                     x.Person.LastName.Contains(lastName)));

            }

            if (filters.FirstMohagheghId.HasValue)
            {
                query = query.Where(x => x.FirstMohagheghId == filters.FirstMohagheghId.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    Tahghigh = x,
                    Supervisor = x.Moshavereh.Case.CasePersons,
                    FirstMohaghegh = x.FirstMohaghegh,
                    SecondMohaghegh = x.SecondMohaghegh
                })
                .Select(x => new TahghighListDTO
                {
                    Id = x.Tahghigh.Id,
                    MoshaverehId = x.Tahghigh.MoshaverehId,
                    CaseNumber = x.Tahghigh.CaseNumber ?? string.Empty,

                    SupervisorFirstName = x.Supervisor
                                                    .Where(x => x.RelationId == 1)
                                                    .Select(x => x.Person.FirstName)
                                                    .SingleOrDefault() ?? string.Empty,
                    
                    SupervisorLastName = x.Supervisor
                                                    .Where(x => x.RelationId == 1)
                                                    .Select(x => x.Person.LastName)
                                                    .SingleOrDefault() ?? string.Empty,
                    
                    TahghighDate = x.Tahghigh.TahghighDate,
                    
                    FirstMohagheghId = x.FirstMohaghegh.Id,
                    FirstMohagheghFirstName = x.FirstMohaghegh.Firstname,
                    FirstMohagheghLastName = x.FirstMohaghegh.Lastname,
                    FirstMohagheghFullName = x.FirstMohaghegh.Firstname + " " + x.FirstMohaghegh.Lastname,
                    
                    SecondMohagheghId = x.SecondMohaghegh.Id,
                    SecondMohagheghFirstName = x.SecondMohaghegh.Firstname,
                    SecondMohagheghLastName = x.SecondMohaghegh.Lastname,
                    SecondMohagheghFullName = x.SecondMohaghegh.Firstname + " " + x.SecondMohaghegh.Lastname,

                    MohagheghIdeaId = x.Tahghigh.MohagheghIdeaId,
                    MohagheghIdeaTitle = x.Tahghigh.MohagheghIdea.Title,

                    CaseStageId = x.Tahghigh.Case.CaseStageId,
                    CaseStageDesc = x.Tahghigh.Case.CaseStage.CaseStageDesc
                }).ToListAsync();
        }

        public async Task<TahghighSingleDTO> GetTahghighSingle(int id)
        {
            return await _context.Tahghigh
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new TahghighSingleDTO
                {
                    Id = x.Id,
                    TahghighDate = x.TahghighDate,
                    CaseNumber = x.CaseNumber,
                    ClientDescription = x.ClientDescription,
                    FirstMohagheghId = x.FirstMohagheghId,
                    FirstMohagheghName = x.FirstMohaghegh.Firstname + " " + x.FirstMohaghegh.Lastname,
                    SecondMohagheghId = x.SecondMohagheghId,
                    SecondMohagheghName = x.SecondMohaghegh.Firstname + " " + x.SecondMohaghegh.Lastname,
                    MohagheghIdeaId = x.MohagheghIdeaId,
                    MohagheghIdeaTitle = x.MohagheghIdea.Title,
                    MohagheghDescription = x.MohagheghDescription,

                    TahghighAttachments = x.Attachments.Where(x => x.TahghighId == id).Select(a => new TahghighAttachments
                    {
                        AttachmentId = a.Id,
                        TahghighId = a.TahghighId.Value,
                        AttachmentType = a.AttachmentType,
                        Attach = a.Attach,
                    }).ToList()

                }).FirstOrDefaultAsync();
        }
    }
}
