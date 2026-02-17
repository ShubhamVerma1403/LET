using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public Nullable<int> TechId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string Headline { get; set; }
        public string TopText { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public string CUrl { get; set; }
        public string BottomText { get; set; }
    }
}