using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class JobListModel
    {
        public int Id { get; set; }
        public string Position { get; set; }
        public string JobDescription { get; set; }
        public string Summary { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
}