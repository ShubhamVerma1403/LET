using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class VendorViewModel
    {
        public int VId { get; set; }
        public string VName { get; set; }
        public string VLogoPath { get; set; }
        public decimal? frequency { get; set; }
        public string Url { get; set; }
        public int CourseCount { get; set; }
    }


    public class HomeVendorViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public decimal? frequency { get; set; }
        public string Url { get; set; }
        public int CourseCount { get; set; }
        public int Duration { get; set; }
    }
    public class  HomeListViewModel
    {
        public List<VendorViewModel> VendorList { get; set; }
        public List<TechnologyViewModel> TechnologyList { get; set; }
        public List<CourseViewModel> CourseList { get; set; }
    }

    public partial class HomeVendorTechCourseListResultModel
    {
        public string VendorList { get; set; }
        public string TechList { get; set; }
        public string CourseList { get; set; }
    }

}