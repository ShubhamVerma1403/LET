using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class JobModel
    {
        public int Id { get; set; }
        public Nullable<int> CourseId { get; set; }
        public string CourseName { get; set; }
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
    }
}