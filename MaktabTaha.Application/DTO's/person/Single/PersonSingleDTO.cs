using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.person.Single
{
    public class PersonSingleDTO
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
        public string UnemploymentReasonName { get; set; }

        public int SadatStatusId { get; set; }
        public string SadatStatusName { get;set; }
    }
}
