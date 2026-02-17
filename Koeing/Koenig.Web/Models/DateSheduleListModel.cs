using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class DateSheduleListModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string  CourseName { get; set; }
        public string Price { get; set; }
        public string Url { get; set; }
        public string MetaDescription { get; set; }
        public int Duration { get; set; }
        
    }
    public class VendorDateSheduleListModel
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }
}