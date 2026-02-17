using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{

    public class VendorSiteMapModel
    {
        public int VendorId { get; set; }
        public string VName { get; set; }
        public string Url { get; set; }
        public decimal Frequency { get; set; }
        public string TechModule { get; set; }
        public string CourseModul { get; set; }
        public List<TechSiteMapModel> TechList { get; set; }
        public List<CourseSiteMapModel> CourseList { get; set; }
    }

    public class TechSiteMapModel
    {
        public int TECHID { get; set; }
        public string TECHNAME { get; set; }
        public string Url { get; set; }
        public decimal? Frequency { get; set; }
        public List<NewTechnologyCourseModel> CourseList { get; set; }
    }

    public class CourseSiteMapModel
    {
        public int CId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }

    }

}