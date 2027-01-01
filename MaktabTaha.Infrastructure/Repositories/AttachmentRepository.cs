using MaktabTaha.Application.DTO_s.attachment.List;
using MaktabTaha.Application.DTO_s.attachment.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class AttachmentRepository : GenericRepository<int, Attachments>, IAttachmentRepository
    {
        private readonly ApplicationDbContext _context;
        public AttachmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<AttachmentListDTO>> SearchAttachmentList(SearchAttachmentDTO filters)
        {

            var query = _context.Attachment
                .AsNoTracking()
                .AsQueryable();

            if (filters.PersonId.HasValue)
            {
                query = query.Where(x => x.PersonId == filters.PersonId.Value);
            }

            if (filters.CaseId.HasValue)
            {
                query = query.Where(x => x.CaseId == filters.CaseId.Value);
            }

            if (filters.MoshaverehId.HasValue)
            {
                query = query.Where(x => x.MoshaverehId == filters.MoshaverehId.Value);
            }

            if (filters.TahghighId.HasValue)
            {
                query = query.Where(x => x.TahghighId == filters.TahghighId.Value);
            }

            if (filters.DonorId.HasValue)
            {
                query = query.Where(x => x.DonorId == filters.DonorId.Value);
            }

            if (filters.TasvibId.HasValue)
            {
                query = query.Where(x => x.TasvibId == filters.TasvibId.Value);
            }
            
            if (filters.OnvaniPageId.HasValue)
            {
                query = query.Where(x => x.OnvaniPageId == filters.OnvaniPageId.Value);
            }

            if (filters.CaseHelpsHistoryId.HasValue)
            {
                query = query.Where(x => x.CaseHelpsHistoryId == filters.CaseHelpsHistoryId.Value);
            }

            return await query.OrderBy(x => x.CreatedDate)
                .Select(x => new AttachmentListDTO
                {
                    Id = x.Id,
                    AttachmentType = x.AttachmentType,
                    Attach = x.Attach,
                    PersonId = x.PersonId,
                    CaseId = x.CaseId,
                    MoshaverehId = x.MoshaverehId,
                    TahghighId = x.TahghighId,
                    DonorId = x.DonorId,
                    TasvibId = x.TasvibId,
                    OnvaniPageId = x.OnvaniPageId,
                    CaseHelpsHistoryId = x.CaseHelpsHistoryId
                }).ToListAsync();
        }
    }
}
