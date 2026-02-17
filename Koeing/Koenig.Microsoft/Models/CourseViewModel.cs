using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Microsoft.Models
{
    public class CourseViewModel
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
        public string CoursePreRequisites { get; set; }
        public bool IsWorkshop { get; set; }
        public List<CourseFeeViewModel> DateFees { get; set; }
    }

    public class CourseFeeViewModel
    {
        public Nullable<int> CourseId { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public Nullable<int> PS { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Month {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }           
          }

    }
}