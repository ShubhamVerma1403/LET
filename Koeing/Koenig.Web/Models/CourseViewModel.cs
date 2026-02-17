using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class CourseViewModel
    {
        public int CId { get; set; }
        public string CName { get; set; }
        public string CCode { get; set; }
        public string MenuName { get; set; }
        public string PSName { get; set; }
        public string Summary { get; set; }
        public Nullable<int> CorderNew { get; set; }
        public Nullable<int> StDuration { get; set; }    
        public string CourseURL { get; set; }
        public string Heading { get; set; }
        public decimal? Frequency { get; set; }
    }
}