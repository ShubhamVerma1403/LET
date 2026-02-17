using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogModel
    {
        public int Id { get; set; }
        public string url { get; set; }
        public string Heading { get; set; }
        public string Body { get; set; }
    }
}