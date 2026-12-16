using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.lifePensionPay.Search
{
    public class LifePensionPaySearchDTO
    {
        public int? CaseNumberFrom { get; set; }
        public int? CaseNumberTo { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        
    }
}
