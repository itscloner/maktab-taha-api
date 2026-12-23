using MaktabTaha.Domain.Entites;

namespace MaktabTaha.Application.DTO_s.lifePensionPay.Single
{
    public class LifePensionPaySingleDTO
    {
        public int Id { get; set; }
        public int LifePensionId { get; set; } // شماره مستمری
        public string PayDate { get; set; }
        public string CaseNumber { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Stage { get; set; }

    }
}
