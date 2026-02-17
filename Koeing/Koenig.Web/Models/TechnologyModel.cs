using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class TechnologyModel
    {

        public int TECHID { get; set; }
        public string TECHNAME { get; set; }
        public string Url { get; set; }
        public string CourseCount { get; set; }
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public List<string> VendorIdList { get; set; }
    }
}