using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogRecentPostModel
    {
        public string Url { get; set; }
        public string ImageLUrl { get; set; }
        public string ImageMUrl { get; set; }
        public string ImageSUrl { get; set; }
        public string Heading { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryHeading { get; set; }
        public string MetaDescription { get; set; }

    }
}