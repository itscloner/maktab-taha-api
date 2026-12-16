using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.lifePensionPay.List
{
    public class LifePensionPayListDTO
    {
        public string CaseNumber { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public decimal Money { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string Stage { get; set; }
    }
}
