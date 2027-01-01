using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using OfficeOpenXml.Table.PivotTable;

namespace MaktabTaha.Domain.Entites
{
    public class CaseHelpsHistory : BaseEntity<int>
    {
        // شماره سوابق همان Id در BaseEntity است

        public string CaseNumber { get; set; }
        public Case Case { get; set; }

        public int RequestTypeId { get; set; }
        public RequestType RequestType { get; set; }

        public string? StartDate { get; set; }
        public string? EndDate { get; set; }

        public decimal MonthlyMoneyAmount { get; set; }
        public decimal AllMoneyAmounts { get; set; }

        public string? Description { get; set; }

        public CaseHelpsHistoryStatusEnum CaseHelpsHistoryStatus { get; set; } // تحت بررسی و تایید

        public List<Attachments> Attachments { get; set; }

    }
}
