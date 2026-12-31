using MaktabTaha.Domain.Entites.BaseEntities;

namespace MaktabTaha.Application.DTO_s.caseDesc.Single
{
    public class CaseSingleDTO
    {
        public int Id { get; set; }
        public string CaseNumber { get; set; }

        public int RequestId { get; set; }
        public int CaseTypeId { get; set; }
        public string CaseTypeName { get; set; }
        public int PrivatenessStatusId { get; set; }
        public string PrivatenessStatusName { get; set; }
        public int HouseHeadStatusId { get; set; }
        public string HouseHeadStatusName { get; set; }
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


        // مرحله پرونده
        public int CaseStageId { get; set; }
        public string CaseStageName { get; set; }

        // وضعیت فعال
        public string ActiveStatusName { get; set; }
        public List<CaseDetailPersons> CaseDetailPersons { get; set; }

    }


    public class CaseDetailPersons
    {
        public int Id { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NickName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string Mobile { get; set; }
        public string HomeNumber { get; set; }
        public int GenderId { get; set; }
        public string GenderName { get; set; }
        public DateTime BirthDate { get; set; }
        public string ShenasnamehNumber { get; set; }
        public string ShenasnamehSeries { get; set; }
        public int BirthProvinceId { get; set; }
        public string BirthProvinceName { get; set; }
        public int BirthCityId { get; set; }
        public string BirthCityName { get; set; }
        public int MaritalStatusId { get; set; }
        public string MaritalStatusName { get; set; }
        public int NationalityId { get; set; }
        public string NationalityName { get; set; }
        public int ReligonId { get; set; }
        public string ReligonName { get; set; }
        public int JobId { get; set; }
        public string JobName { get; set; }
        public int SkillId { get; set; }
        public string SkillName { get; set; }
        public string Interest { get; set; }
        public string Wish { get; set; }
        public int DependancyStatusId { get; set; }
        public string DependencyStatusName { get; set; }
        public int EducationStatusId { get; set; }
        public string EducationStatusName { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationLevelName { get; set; }
        public string AverageScore { get; set; }
        public int OrphanStatusId { get; set; }
        public string OrphanStatusName { get; set; }
        public decimal? Income { get; set; }
        public string? IncomeDesc { get; set; }
        public int PhysicalStatusId { get; set; }
        public string PhysicalStatusName { get; set; }
        public string SicknessType { get; set; }
        public int EmploymentStatusId { get; set; }
        public string EmploymentStatusName { get; set; }
        public int UnemploymentReasonId { get; set; }
        public string UnemploymentStatusName { get; set; }

        // وضعیت سادات
        public int SadatStatusId { get; set; }
        public string SadatStatusName { get; set; }

        public int RelationId { get; set; }
        public string RelationName { get; set; }
    }

}


