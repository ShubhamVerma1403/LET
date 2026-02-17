using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class KoenigCraftedCourseModel
    {
        public int CId { get; set; }
        public Nullable<int> BaseCourseId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string CraftedCourseName { get; set; }
        public string BaseCourseName { get; set; }
        public string VName { get; set; }
        public string CraftedCourseUrl { get; set; }
        public string BaseCourseNameURL { get; set; }
        public Nullable<int> StDuration { get; set; }
        public string Online_fee { get; set; }
        public string GtFee { get; set; }
        public List<KoenigCraftedCoursDateeModel> Date { get; set; }
        public string UploadFilePath { get; set; }
    }
    public class KoenigCraftedCoursDateeModel
    {
        public string SCStatus { get; set; }
        public int AssigmentID { get; set; }
        public string CName { get; set; }
        public Nullable<System.DateTime> CourseSDate { get; set; }
        public Nullable<System.DateTime> CourseEDate { get; set; }
        public string SesSTime { get; set; }
        public string SesETime { get; set; }
        public Nullable<decimal> Duration { get; set; }
        public string Mode { get; set; }
        public string DeliveryName { get; set; }
    }

}