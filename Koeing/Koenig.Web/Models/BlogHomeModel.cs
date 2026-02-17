using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogHomeModel
    {
        public List<BlogCategoryModel1> blogCategoryList { get; set; }
        public List<BlogCategoryModel1> blogMostPopularList { get; set; }
        public List<BlogCategoryModel1> blogArticleList { get; set; }
        public List<BlogCategoryModel1> blogCategoryNameList { get; set; }
    }

    public class BlogCategoryModel1
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = "";
        public string CategoryDescription { get; set; } = "";
        public string CategoryTitle { get; set; } = "";
        public string CategoryKeywords { get; set; } = "";
        public int SequenceNo { get; set; } = 0;
        public string CategoryHeading { get; set; } = "";
        public string Url { get; set; } = "";
        public string Heading { get; set; } = "";
        public string imagepath { get; set; } = "";
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string Title { get; set; } = "";
        public string Keywords { get; set; } = "";
        public string Technology { get; set; } = "";
        public string ImageSUrl { get; set; } = "";
        public string ImageMUrl { get; set; } = "";
        public string ImageLUrl { get; set; } = "";
        public string MetaDescription { get; set; } = "";
        public Nullable<int> AuthorId { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public Nullable<int> BlogViews { get; set; }
        public string AuthorName { get; set; } = "";
        public string AuthorUrl { get; set; } = "";
        public string AuthorDescription { get; set; } = "";
        public string AuthorWebsite { get; set; } = "";
        public string BlogCategoryUrl { get; set; } = "";

    }

}