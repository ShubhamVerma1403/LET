using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AllDataModel
    {
        
        public int? Id { get; set; }
        public string Heading { get; set; }
        public string OverViewHeading { get; set; }
        public string CourseIntro { get; set; }
        public string URL { get; set; }
        public string CoursePreRequisites { get; set; }
        public string Summary { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public bool? IsShowFaq { get; set; }
        public bool? IsShowfeedback { get; set; }      
        public int? Type { get; set; }        
        public string CouseAudience { get; set; }
        public string VtTopText { get; set; }
        public string VtBottomText { get; set; }
        public string overview_heading { get; set; }
    }
}