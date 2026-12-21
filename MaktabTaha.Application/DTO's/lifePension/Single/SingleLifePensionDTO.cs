using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.lifePension.Single
{
    public class SingleLifePensionDTO
    {
        public DateTime TasvibDate { get; set; }
        public int TasvibId { get; set; }
        public string CaseNumber { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }
        public LifePensionStatusEnum LivePensionStatus { get; set; }
        public string LifePensionStatusName { get; set; }
        public string? NotActiveReason { get; set; }
    }
}
