using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class TopicModel
    {
        public string CName { get; set; }
        public int CID { get; set; }
        public string CourseURL { get; set; }
        public string DisplayName { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public Nullable<bool> TBTFlag { get; set; }
        public Nullable<bool> NoIndex { get; set; }
        public string Description { get; set; }

       public List<SubTopic> SubTopic  { get; set; }
}
    public class SubTopic
    {
        public string topicName { get; set; }

    }


}