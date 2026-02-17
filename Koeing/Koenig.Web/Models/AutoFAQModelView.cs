using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AutoFAQModelView
    {
        public int Id { get; set; }
        public string FAQId { get; set; }
        public string FAQType { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int ClickFrequency { get; set; }
    }
}