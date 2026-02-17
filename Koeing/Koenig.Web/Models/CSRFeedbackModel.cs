using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class CSRFeedbackModel
    {
        public int Id { get; set; }
        public long? studentId { get; set; }
        public string StudentName { get; set; }
        public string F_Date { get; set; }
        public string Remarks { get; set; }
        public string Feed_File { get; set; }
        public string F_Type { get; set; }
        public int? F_Rating { get; set; }
        public string F_VedioLink { get; set; }
    }
}