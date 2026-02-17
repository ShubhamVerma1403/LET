using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class Proc_SearchQubits_Result
    {
        public int QuesId { get; set; }
        public string Question { get; set; }
        public string Ans1 { get; set; }
        public string Ans2 { get; set; }
        public string Ans3 { get; set; }
        public string Ans4 { get; set; }
        public string Ans5 { get; set; }
        public int Tag1 { get; set; }
        public int Tag2 { get; set; }
        public int Tag3 { get; set; }
        public int Tag4 { get; set; }
        public int Tag5 { get; set; }
        public int CId { get; set; }
        public string CName { get; set; }
        public string SearchKey { get; set; }
        public string CourseDetail { get; set; }
        public List<Proc_SearchQubitsCourseDetail_Result> CourseList { get; set; }
    }

    public class Proc_SearchQubitsCourseDetail_Result
    {
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public decimal Frequency { get; set; }
    }


}