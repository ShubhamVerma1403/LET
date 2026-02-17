using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogDetailModel
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string Heading { get; set; }
        public string Body { get; set; }
        public string imagepath { get; set; }
        public string title { get; set; }
        public string Keywords { get; set; }
        public string technology { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string MetaDescription { get; set; }
    }
}