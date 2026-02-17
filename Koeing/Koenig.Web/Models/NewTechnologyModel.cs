using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
   
    public class NewTechnologyModel
    {
        public int VendorId { get; set; }
        public int TECHID { get; set; }
        public string TECHNAME { get; set; }
        public string Url { get; set; }
        public int Type { get; set; }
        public List<NewTechnologyCourseModel> CourseList { get; set; }
    }
    public class NewTechnologyCourseModel
    {
        public int CourseId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public decimal? Frequency { get; set; }
        public string cType { get; set; }
        public int? Duraion { get; set; }
    }
    public class proc_GetBaner_Result
    {
        public int Id { get; set; }
        public string BannerPath { get; set; }
        public int ImageType { get; set; }
        public string RedirectPageUrl { get; set; }
      
    }
}