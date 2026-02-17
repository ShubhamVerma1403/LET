using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class CourseCalendarModel
    {
        public List<CourseCalendarModelList> CourseList { get; set; }
        public List<LogoModel> LogoList { get; set; }
    }

    public class CourseCalendarModelList
    {
        public string Course { get; set; }
        public string IndSchedule { get; set; }
    }
}