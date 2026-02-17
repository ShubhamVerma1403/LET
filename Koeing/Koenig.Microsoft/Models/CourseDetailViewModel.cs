using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Microsoft.Models
{
    public class CourseDetailViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseURL { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string UploadFilePath { get; set; }
        public Nullable<int> StDuration { get; set; }
        public Nullable<decimal> OldIndiaFee { get; set; }
        public Nullable<decimal> IndiaFee { get; set; }
        public Nullable<decimal> OldDubaiFee { get; set; }
        public Nullable<decimal> DubaiFee { get; set; }
        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }
        public bool IsWorkshop { get; set; }
    }
}