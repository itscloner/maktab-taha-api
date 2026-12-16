using MaktabTaha.Domain.Common;
using Microsoft.VisualBasic;

namespace MaktabTaha.Domain.Entites
{
    public class LifePensionPay : BaseEntity<int>
    {
        // Id این جدول شماره مستمری پرداخت است
        public int LifePensionId { get; set; } // شماره مستمری
        public LifePension LifePension { get; set; }
        public DateTime PayDate { get; set; }
        public string CaseNumber { get; set; }
        public Case Case { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public int Year { get; set; } 
        public int Month { get; set; }
        public string Stage { get; set; }
    }
}
