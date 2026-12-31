using MaktabTaha.Domain.Entites.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.caseDesc.Single
{
    public class CaseMoshaverehSingleDTO
    {
        public int Id { get; set; }
        public int SupervisorId { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public int HouseHeadStatusId { get; set; }
        public string HouseHeadStatusName { get; set; }
        
        public int CaseStageId { get; set; }
        public string CaseStageName { get; set; }


        public string CaseNumber { get; set; }

        public int RequestId { get; set; }
        public int CaseTypeId { get; set; }
        public string CaseTypeName { get; set; }
        public int PrivatenessStatusId { get; set; }
        public string PrivatenessStatusName { get; set; }

        public int ReferrerId { get; set; }
        public string ReferrerName { get; set; }

        //اطلاعات سکونت
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string AddressDesc { get; set; }
        public string PostalCode { get; set; }
        public int AreaId { get; set; }
        public string AreaName { get; set; }

        //آدرس در نقشه
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string PhoneNumber { get; set; }
        public string HomeNumber { get; set; }

        // اطلاعات مالی 
        public string AccountName { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string BankBranchName { get; set; }
        public string BankBranchCode { get; set; }
        public string AccountNumber { get; set; }
        public string IBAN { get; set; }
        public string CardNumber { get; set; }


        // وضعیت فعال
        public string ActiveStatusName { get; set; }
        public List<CaseDetailPersons> CaseDetailPersons { get; set; }
    }
}
