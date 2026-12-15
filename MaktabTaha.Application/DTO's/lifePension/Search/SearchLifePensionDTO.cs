using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.lifePension.Search
{
    public class SearchLifePensionDTO
    {
        public string? CaseNumber { get; set; }
        public LifePensionStatusEnum? LifePensionStatusEnum { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
    }
}
