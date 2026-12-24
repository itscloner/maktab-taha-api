using MaktabTaha.Application.DTO_s.attachment.List;
using MaktabTaha.Application.DTO_s.attachment.Search;
using MaktabTaha.Application.DTO_s.caseDesc.List;
using MaktabTaha.Application.DTO_s.caseDesc.Search;
using MaktabTaha.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface IAttachmentRepository : IGenericRepository<int, Attachments>
    {
        Task<List<AttachmentListDTO>> SearchAttachmentList(SearchAttachmentDTO filters);

    }
}
