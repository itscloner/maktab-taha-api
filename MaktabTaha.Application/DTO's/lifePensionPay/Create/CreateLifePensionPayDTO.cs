namespace MaktabTaha.Application.DTO_s.lifePensionPay.Create
{
    public class CreateLifePensionPayDTO
    {
        public int LifePensionId { get; set; }
        public DateTime PayDate { get; set; }
        public string CaseNumber { get; set; }
        public decimal Money { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string Stage { get; set; }
    }
}
