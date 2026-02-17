using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class WhatsNewModel
    {             
        public DateTime? CreatedOn { get; set; }

        public List<WhatsNewListModel> whatsNewList { get; set; }
    }

    public class WhatsNewListModel
    {
        public int CId { get; set; }
        public string CName { get; set; }
        public string CCode { get; set; }
        public string CourseURL { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int NewVersion { get; set; }
        public string NewVersionUrl { get; set; }
    }
}