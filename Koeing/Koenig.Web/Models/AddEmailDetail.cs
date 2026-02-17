using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AddEmailDetail
    {
        public string Body { get; set; }
        public string from { get; set; }
        public string to { get; set; }
        public string BCC { get; set; }
        public string CC { get; set; }
        public string subject { get; set; }
        public string Attachment { get; set; }
        public string Service_Name { get; set; }
        public string Developer_Id { get; set; }
    }
}