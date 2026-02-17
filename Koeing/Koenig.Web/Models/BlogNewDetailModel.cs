using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BlogNewDetailModel
    {
        public int BlogId { get; set; }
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
        public Nullable<int> AuthorId { get; set; } = 0;
        public Nullable<int> CategoryId { get; set; } = 0;
        public Nullable<int> BlogViews { get; set; } = 0;
        public string AuthorName { get; set; } = "";
        public string AuthorUrl { get; set; } = "";
        public string AuthorDescription { get; set; } = "";
        public string AuthorWebsite { get; set; } = "";

        public string Body { get; set; } = "";
        public Nullable<System.DateTime> BlogUpdatedOn { get; set; }
        public string CategoryMetaTitle { get; set; } = "";
        public string MetaTitle { get; set; } = "";
        public string BottomContent { get; set; } = "";
        public string ImageUrl { get; set; } = "";

        public List<BlogCommentModel1> blogComment { get; set; }
        public List<BlogRecentPostModel1> blogRecentPost { get; set; }
        public List<BlogRecentPostModel1> blogRecentArticle { get; set; }
        public List<BlogAssociatedCourse> blogAssociatedCourse { get; set; }
        public BlogAuthorDetialModel blogAuthorDetialModel { get; set; }
        public List<BlogTechModel> blogTechList { get; set; }
    }

    public class BlogAuthorDetialModel {
        public string Intro { get; set; } = "";
        public string ProfileImage { get; set; } = "";
        public string TrainerName { get; set; } = "";
        public string OffEmailId { get; set; } = "";
        public string OffPhone { get; set; } = "";
        public int Path { get; set; } = 0;
        public string imagepath { get; set; } = "";
    }


    public class BlogTechModel
    {
        public int Id { get; set; }
        public string TechName { get; set; } = "";
        public string TechnologyName { get; set; } = "";
        public string CUrl { get; set; } = "";
        public decimal Frequency { get; set; }  
    }

    public class BlogCommentModel1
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


    public class BlogRecentPostModel1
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


    public class BlogAssociatedCourse
    {
        public string CId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public string StDuration { get; set; }
        public string StDurationHour { get; set; }
        public string CCode { get; set; }
        public string Heading { get; set; }
    }


}