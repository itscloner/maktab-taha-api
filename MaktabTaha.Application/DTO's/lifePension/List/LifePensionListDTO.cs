using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.lifePension.List
{
    public class LifePensionListDTO
    {
        public string CaseNumber { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public decimal PensionMoney { get; set; }
        public DateTime TasvibDate { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }
    }
}
