using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class FeedbackModel
    {
        public Nullable<long> StdId { get; set; }
        public int QId { get; set; }
        public string Question { get; set; }
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string TextAnswer { get; set; }
        public Nullable<System.DateTimeOffset> CourseSDate { get; set; }
        public string CName { get; set; }
        public string displaydate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string star { get; set; }
    }

    public class FeedbackListModel
    {
         
        public int QId { get; set; }
        public string Question { get; set; }
        public List<FeedbackModel> FeedbackList { get; set; }
        
    }
}