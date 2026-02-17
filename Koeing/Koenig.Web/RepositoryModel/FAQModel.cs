using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.RepositoryModel
{
    public class VendorFAQModel
    {
        public int? VendorId { get; set; }
        public int? QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}