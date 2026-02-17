using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogCommentModel
    {
        public long Id { get; set; } = 0;
        public string Comment { get; set; } = "";
        public string Name { get; set; } = "";
        public string EmailId { get; set; } = "";
        public string Website { get; set; } = "";
        public Nullable<int> BlogId { get; set; } = 0;      
        public string Reply { get; set; } = "";
        public Nullable<int> ReplyBy { get; set; } = 0;
        public Nullable<int> CommentId { get; set; } = 0;
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
}