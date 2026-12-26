using MaktabTaha.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.tahghigh.List
{
    public class TahghighListDTO
    {
        //شماره تحقیق
        public int Id { get; set; }
        public int MoshaverehId { get; set; } // شماره پیش تحقیق
        public string CaseNumber { get; set; }
        public string? SupervisorFirstName { get; set; }
        public string? SupervisorLastName { get; set; }
        public DateTime TahghighDate { get; set; }
        public int FirstMohagheghId { get; set; }
        public string FirstMohagheghFirstName { get; set; }
        public string FirstMohagheghLastName { get; set; }
        public string FirstMohagheghFullName { get; set; }
        public int SecondMohagheghId { get; set; }
        public string SecondMohagheghFirstName { get; set; }
        public string SecondMohagheghLastName { get; set; }
        public string SecondMohagheghFullName { get; set; }
        public int MohagheghIdeaId { get; set; }
        public string MohagheghIdeaTitle { get; set; }

        public int CaseStageId { get; set; }
        public string CaseStageDesc { get; set; }


    }
}
