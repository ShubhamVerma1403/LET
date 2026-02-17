using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class SocialResponsibility
    {
        public List<LiveCSRModel> LiveCSRList { get; set; }
        public List<VocationalProjectModel> VocationalProjectList { get; set; }        
        public List<VocationalProjectDetailModel> VocationalProjectDetailList { get; set; }
        public List<CSRFeedbackModel> CSRFeedbackList { get; set; }
    }
    public class LiveCSRModel
    {
        public int classId { get; set; }
        public int? className { get; set; }
        public string subjectName { get; set; }
        public int subjectId { get; set; }
        public int? StudentEnroll { get; set; }
    }
    public class VocationalProjectModel
    {      
        public int? StudentEnroll { get; set; }       
        public int? StudentPlacement { get; set; }
    }
    public class VocationalProjectDetailModel
    {
        public int? CorperateId { get; set; }
        public decimal? StartingSalary { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string CorporateName { get; set; }
        public string Name { get; set; }
    }
}