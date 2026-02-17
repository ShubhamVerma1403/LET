using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AllCourseModel
    {
        public string CoursesCertifications { get; set; }
        public string CourseContents { get; set; }
        public string FileCourseContents { get; set; }
        public string Duration { get; set; }
        public string Fee { get; set; }
        public string Dates { get; set; }
        public int TotalCount { get; set; }
        public int Id { get; set; }
        public string Ctype { get; set; }
        public string CourseUrl { get; set; }
        public string ExamCode { get; set; }
        public List<CourseSsTable1> SsTable1 { get; set; }
        public int StDuration { get; set; }
        public string country { get; set; }
    }
}