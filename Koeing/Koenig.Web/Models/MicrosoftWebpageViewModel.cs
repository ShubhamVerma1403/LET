using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class MicrosoftWebpageViewModel
    {
        public int CId { get; set; }
        public string Code { get; set; }
        public string Cname { get; set; }
        public DateTime StartDate { get; set; }
        public List<MicrosoftWebpageViewModel>  DateList { get; set; }

    }
}