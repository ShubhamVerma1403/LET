using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ParentTopMenu
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public List<ChieldTopMenu> ChieldTopMenuList { get; set; }
    }
    public class ParentMenu
    {
        public List<ParentTopMenu> ParentTopMenuList { get; set; }
        public List<ParentTopMenu> CourseList { get; set; }
        public List<ParentTopMenu> NewCourseList { get; set; }
    }
    public class ChieldTopMenu
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public decimal? Frequency { get; set; }
    }
}