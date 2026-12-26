using MaktabTaha.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.DTO_s.Moshavereh.List
{
    public class MoshaverehListDTO
    {
        public int Id { get; set; } 
        public string CaseNumber { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public DateTime MoshaverehDate { get; set; }
        public string ClientRequestDescription { get; set; }
        public string MoshaverIdea { get; set; }
        public string MoshaverFirstName { get; set; }
        public string MoshaverLastName { get; set; }
        public string MoshaverFullName { get; set; }

        public int CaseStageId { get; set; }
        public string CaseStageDesc { get; set; }



    }
}
