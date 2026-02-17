using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class EmployeeTestimonialModel
    {
        public List<JobListModel> JobList { get; set; }
        public List<EmployeeTestimonialListModel> EmployeeTestimonialList { get; set; }
    }
    public class EmployeeTestimonialListModel
    {
        public int Id { get; set; }
        public Nullable<int> EMPId { get; set; }
        public string FeedBack { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhotoPath1 { get; set; }
        public string PhotoPath2 { get; set; }
        public string Designation { get; set; }
        public int DesignationId { get; set; }
    }
}