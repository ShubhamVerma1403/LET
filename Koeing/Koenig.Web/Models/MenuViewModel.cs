using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class MenuViewModel
    {
        public string VendorName { get; set; }
        public string VendorUrl { get; set; }
        public decimal? frequency { get; set; }

        public List<MenuCourseModel> CourseUrl { get; set; }

    }

    public class MenuCourseModel
    {
        public string  CourseName { get; set; }
        public string CourseUrl { get; set; }
    }
    public class FAQTrackModel
    {
        public int PageId { get; set; }
        public string PageType { get; set; }
        public int PageTypeId { get; set; }
        public string FAQId { get; set; }
        [AllowHtml]
        public string Question { get; set; }
        [AllowHtml]
        public string Answer { get; set; }
        public string FAQType { get; set; }
    }
}