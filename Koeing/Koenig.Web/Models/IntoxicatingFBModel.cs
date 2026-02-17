using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class IntoxicatingFBModel
    {
        public int SCId { get; set; }
        public int TrainerBatchId { get; set; }
        public DateTime DATE { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Course { get; set; }
        public string Mode { get; set; }
        public string CCEName { get; set; }
        public string CCEManager { get; set; }
        public string TrainerName { get; set; }
        public int trainer_emp_code { get; set; }
        public int Rating { get; set; }
        public string Feedback { get; set; }
        public string TrainerReportingManager { get; set; }
        public DateTime DOJ { get; set; }
        public int trainer_role { get; set; }
        public int Type { get; set; }
        public int IsAttempted { get; set; }
        public bool IsOldFlag { get; set; }
        public string cityname { get; set; }
    }
}