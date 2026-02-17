using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Github4trainers.Models
{
    public class CourseDetailModel
    {
        public int? TypeId { get; set; }
        public string TypeName { get; set; }

        public List<Course> CourseModel { get; set; }
    }

    public class Course
    {
        public string Description { get; set; }
        public string VideoLink { get; set; }
        public string QMSPicturePath { get; set; }
    }
}