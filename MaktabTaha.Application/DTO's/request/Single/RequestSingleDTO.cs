using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.Requests.Single
{
    public class RequestSingleDTO
    {
        public int Id { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestDescription { get; set; }

        public int RequestTypeId { get; set; }
        public string RequestTypeTitle { get; set; }

        public string FullName { get; set; }
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string NationalCode { get; set; }

        public int HouseHeadStatusId { get; set; }
        public string HouseHeadStatusTitle { get; set; }

        public int GenderId { get; set; }
        public int GenderTitle { get; set; }
        public int RefererId { get; set; }
        public int RefererName { get; set; }

        public int NationaltyId { get; set; }
        public int NationaltyTitle { get; set; }

        public int ProvinceId { get; set; }
        public int ProvinceTitle { get; set; }
        public int CityId { get; set; }
        public int CityTitle { get; set; }

        public string Address { get; set; }
        public string MobileNumber { get; set; }
        public string HomeNumber { get; set; }

        public int AreaId { get; set; }
        public int AreaTitle { get; set; }

        public int ReligonId { get; set; }
        public int ReligonTitle { get; set; }

        //Approve
        public int RequestStatusId { get; set; }
        public string RequestStatusTitle { get; set; }
        public string StatusReason { get; set; }
        public DateTime ApproveDate { get; set; }
        public string OfficerDescription { get; set; }
        public byte[] Attachment { get; set; }
    }
}
