using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ExamCodeViewModel
    {
        public int CourseId { get; set; }
        public int ExamId { get; set; }
        public string Code { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
    }
}