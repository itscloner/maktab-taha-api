using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.donor.Single
{
    public class DonorSingleDTO
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string FatherName { get; set; }
        public string NickName { get; set; }
        public string? NationalCode { get; set; }
        public string ShenasnamehNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public int BirthProvinceId { get; set; }
        public string BirthProvinceName { get; set; }
        public int BirthCityId { get; set; }
        public string BirthCityName { get; set; }
        public int NationalityId { get; set; }
        public string NationalityName { get; set; }
        public int GenderId { get; set; }
        public string GenderName { get; set; }
        public int MaritalStatusId { get; set; }
        public string MaritalStatusName { get; set; }
        public int ReligonId { get; set; }
        public string ReligonName { get; set; }
        public int DonorTypeId { get; set; }
        public string DonorTypeName { get; set; }
        public int JobId { get; set; }
        public string JobName { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationLevelName { get; set; }
        public int EducationStatusId { get; set; }
        public string EducationStatusName { get; set; }
        public string EducationMajor { get; set; }
        public string MobileNumber { get; set; }
        public string HomePhoneNumber { get; set; }
        public string JobPhoneNumber { get; set; }
        public int HouseProvinceId { get; set; }
        public string HouseProvinceName { get; set; }
        public int HouseCityId { get; set; }
        public string HouseCityName { get; set; }
        public string HomeAddress { get; set; }
        public string JobAddress { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public int CharityMainRoleId { get; set; }
        public string CharityMainRoleName { get; set; }
        public DateTime CharityJoinDate { get; set; }
        public int ReferrerId { get; set; }
        public string ReferrerFirstName { get; set; }
        public string ReferrerLastName { get; set; }
        public string ReferrerFullName { get; set; }
        // نحوه آشنایی با خیریه
        public int CharityReferralSourceId { get; set; }
        public string CharityReferralSourceName { get; set; }
        // خدمات قابل ارائه
        public string AvailableServices { get; set; }
    }
}
