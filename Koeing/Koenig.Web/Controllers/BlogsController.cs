using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
// using reCAPTCHA.MVC;
using Koenig.Web.Helpers;

using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Koenig.Web.Controllers
{
    public class BlogsController : BaseController
    {


        string MacIp = "";
        string IP = "";
        public BlogsController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }

        // GET: Blogs
        // old [HttpGet, Route("blog/Index")]
        [HttpGet, Route("blog/Index")]
        public ActionResult Index()
        {
            return RedirectToAction("login", "account");
            BlogHomeModel model = new BlogHomeModel();
            List<BlogCategoryModel1> modelCategoryList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelMostPopularList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelArticleList = new List<BlogCategoryModel1>();
            List<BlogCategoryModel1> modelCategoryNameList = new List<BlogCategoryModel1>();

            try
            {
                DataSet ds = new DataSet();
                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetBlogHomePageAllData";
                cmd.CommandTimeout = 0;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(ds);
                con.Close();



                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        BlogCategoryModel1 mc = new BlogCategoryModel1();
                        mc.Id = int.Parse(ds.Tables[0].Rows[i]["Id"].ToString());
                        mc.CategoryName = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                        mc.CategoryDescription = ds.Tables[0].Rows[i]["CategoryDescription"].ToString();
                        mc.CategoryTitle = ds.Tables[0].Rows[i]["CategoryTitle"].ToString();
                        mc.CategoryKeywords = ds.Tables[0].Rows[i]["CategoryKeywords"].ToString();
                        mc.SequenceNo = int.Parse(ds.Tables[0].Rows[i]["SequenceNo"].ToString());
                        mc.Url = ds.Tables[0].Rows[i]["Url"].ToString();
                        mc.Heading = ds.Tables[0].Rows[i]["Heading"].ToString();
                        mc.imagepath = ds.Tables[0].Rows[i]["ImagePath"].ToString();
                        mc.CreatedOn = string.IsNullOrEmpty(ds.Tables[0].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedOn"].ToString());
                        mc.CreatedBy = int.Parse(ds.Tables[0].Rows[i]["CreatedBy"].ToString());
                        mc.Title = ds.Tables[0].Rows[i]["Title"].ToString();
                        mc.Keywords = ds.Tables[0].Rows[i]["Keywords"].ToString();
                        mc.Technology = ds.Tables[0].Rows[i]["Technology"].ToString();
                        mc.CategoryHeading = ds.Tables[0].Rows[i]["CategoryHeading"].ToString();
                        mc.ImageSUrl = ds.Tables[0].Rows[i]["ImageSUrl"].ToString();
                        mc.ImageMUrl = ds.Tables[0].Rows[i]["ImageMUrl"].ToString();
                        mc.ImageLUrl = ds.Tables[0].Rows[i]["ImageLUrl"].ToString();
                        mc.MetaDescription = ds.Tables[0].Rows[i]["MetaDescription"].ToString();
                        mc.AuthorId = int.Parse(ds.Tables[0].Rows[i]["AuthorId"].ToString());
                        mc.CategoryId = int.Parse(ds.Tables[0].Rows[i]["CategoryId"].ToString());
                        mc.BlogViews = int.Parse(ds.Tables[0].Rows[i]["BlogViews"].ToString());
                        mc.AuthorDescription = ds.Tables[0].Rows[i]["AuthorDescription"].ToString();
                        mc.AuthorUrl = ds.Tables[0].Rows[i]["AuthorUrl"].ToString();
                        mc.AuthorName = ds.Tables[0].Rows[i]["AuthorName"].ToString();
                        mc.AuthorWebsite = ds.Tables[0].Rows[i]["AuthorWebsite"].ToString();
                        mc.BlogCategoryUrl = ds.Tables[0].Rows[i]["CategoryUrl"].ToString();
                        modelCategoryList.Add(mc);
                    }


                    if (ds.Tables.Count > 1)   // Most popular
                    {
                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[1].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[1].Rows[i]["CategoryName"].ToString(),
                                CategoryTitle = ds.Tables[1].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[1].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[1].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[1].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[1].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[1].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[1].Rows[i]["CreatedOn"].ToString()),
                                Title = ds.Tables[1].Rows[i]["Title"].ToString(),
                                CategoryHeading = ds.Tables[1].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[1].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[1].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[1].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[1].Rows[i]["MetaDescription"].ToString(),
                                BlogViews = int.Parse(ds.Tables[1].Rows[i]["BlogView"].ToString()),
                                AuthorName = ds.Tables[1].Rows[i]["AuthorName"].ToString()
                            };
                            modelMostPopularList.Add(mc);
                        }
                    }

                    if (ds.Tables.Count > 2)  //Latest Article
                    {
                        for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[2].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[2].Rows[i]["CategoryName"].ToString(),
                                CategoryDescription = ds.Tables[2].Rows[i]["CategoryDescription"].ToString(),
                                CategoryTitle = ds.Tables[2].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[2].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[2].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[2].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[2].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[2].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[2].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[2].Rows[i]["CreatedOn"].ToString()),
                                CreatedBy = int.Parse(ds.Tables[2].Rows[i]["CreatedBy"].ToString()),
                                Title = ds.Tables[2].Rows[i]["Title"].ToString(),
                                Keywords = ds.Tables[2].Rows[i]["Keywords"].ToString(),
                                Technology = ds.Tables[2].Rows[i]["Technology"].ToString(),
                                CategoryHeading = ds.Tables[2].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[2].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[2].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[2].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[2].Rows[i]["MetaDescription"].ToString(),
                                AuthorId = int.Parse(ds.Tables[2].Rows[i]["AuthorId"].ToString()),
                                CategoryId = int.Parse(ds.Tables[2].Rows[i]["CategoryId"].ToString()),
                                BlogViews = int.Parse(ds.Tables[2].Rows[i]["BlogViews"].ToString()),
                                AuthorDescription = ds.Tables[2].Rows[i]["AuthorDescription"].ToString(),
                                AuthorUrl = ds.Tables[2].Rows[i]["AuthorUrl"].ToString(),
                                AuthorName = ds.Tables[2].Rows[i]["AuthorName"].ToString(),
                                AuthorWebsite = ds.Tables[2].Rows[i]["AuthorWebsite"].ToString(),
                                BlogCategoryUrl = ds.Tables[2].Rows[i]["CategoryUrl"].ToString()
                            };
                            modelArticleList.Add(mc);
                        }

                    }


                    if (ds.Tables.Count > 3)  //Category Name List
                    {
                        for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                        {
                            BlogCategoryModel1 mc = new BlogCategoryModel1()
                            {
                                Id = int.Parse(ds.Tables[3].Rows[i]["Id"].ToString()),
                                CategoryName = ds.Tables[3].Rows[i]["CategoryName"].ToString(),
                                CategoryTitle = ds.Tables[3].Rows[i]["CategoryTitle"].ToString(),
                                CategoryKeywords = ds.Tables[3].Rows[i]["CategoryKeywords"].ToString(),
                                SequenceNo = int.Parse(ds.Tables[3].Rows[i]["SequenceNo"].ToString()),
                                Url = ds.Tables[3].Rows[i]["Url"].ToString(),
                                Heading = ds.Tables[3].Rows[i]["Heading"].ToString(),
                                imagepath = ds.Tables[3].Rows[i]["ImagePath"].ToString(),
                                CreatedOn = string.IsNullOrEmpty(ds.Tables[3].Rows[i]["CreatedOn"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[3].Rows[i]["CreatedOn"].ToString()),
                                Title = ds.Tables[3].Rows[i]["Title"].ToString(),
                                CategoryHeading = ds.Tables[3].Rows[i]["CategoryHeading"].ToString(),
                                ImageSUrl = ds.Tables[3].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[3].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[3].Rows[i]["ImageLUrl"].ToString(),
                                MetaDescription = ds.Tables[3].Rows[i]["MetaDescription"].ToString(),
                                AuthorName = ds.Tables[3].Rows[i]["AuthorName"].ToString(),
                                BlogCategoryUrl = ds.Tables[3].Rows[i]["CategoryUrl"].ToString()

                            };
                            modelCategoryNameList.Add(mc);
                        }
                    }


                }
            }
            catch (Exception ex)
            {

            }

            model.blogArticleList = modelArticleList;
            model.blogMostPopularList = modelMostPopularList;
            model.blogCategoryList = modelCategoryList;
            model.blogCategoryNameList = modelCategoryNameList;


            return View(model);
        }

        //[HttpGet, Route("blog/{courseUrl}")]
        //public ActionResult Details(string courseUrl)
        //{
        //    //courseUrl = "ccsp-or-cissp-which-is-better";
        //    BlogDetailModel model = new BlogDetailModel();
        //    var vm = UnitOfWork.KoenigDB.GetBlogDetailsAllPlus(courseUrl).SingleOrDefault();
        //    model = new BlogDetailModel()
        //    {
        //        Id = vm.Id,
        //        Url = vm.Url,
        //        Heading = vm.Heading,
        //        Body = vm.Body,
        //        imagepath = vm.imagepath,
        //        title = vm.title,
        //        Keywords = vm.Keywords,
        //        technology = vm.technology,
        //        CreatedOn = vm.CreatedOn,
        //        MetaDescription = vm.MetaDescription
        //    };

        //    return View("Details", model);
        //}

        [HttpGet, Route("blog/{courseUrl}")]
        public ActionResult BlogDetails(string courseUrl)
        {
            return RedirectToAction("login", "account");
            //string blogUrl = "test";//not in use
            BlogNewDetailModel model = new BlogNewDetailModel();
            List<BlogCommentModel1> modelCommentList = new List<BlogCommentModel1>();
            List<BlogRecentPostModel1> modelRecentPost = new List<BlogRecentPostModel1>();
            List<BlogRecentPostModel1> modelRecentArticle = new List<BlogRecentPostModel1>();
            List<BlogAssociatedCourse> modelBlogAssociatedCourse = new List<BlogAssociatedCourse>();
            List<BlogTechModel> TechList = new List<BlogTechModel>();
            // var x = UnitOfWork.KoenigDB.GetBlogCategoryAllDetail(blogUrl, courseUrl).SingleOrDefault(); //test for reverse

            if (courseUrl.ToLower() == "a-complete-guide-for-mcsa-certification")
            {
                return Redirect("/blog/what-is-the-certification-replacement-for-the-microsoft-mcse");
            }
            else if (courseUrl.ToLower() == "what-is-business-intelligence-analyst-and-what-they-do")
            {
                return Redirect("/blog/who-is-business-intelligence-analyst-and-what-they-do");
            }
            DataSet ds = new DataSet();
            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.CommandText = "GetBlogDetailPageAllData_V1";
            //cmd.CommandText = "GetBlogDetailPageAllData_V2";
            cmd.CommandText = "GetBlogDetailPageAllData_V3";
            cmd.Parameters.AddWithValue("@blogUrl", courseUrl);
            cmd.CommandTimeout = 0;
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(ds);
            con.Close();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                try
                {
                    model = new BlogNewDetailModel()
                    {
                        BlogId = int.Parse(ds.Tables[0].Rows[0]["BlogId"].ToString()),
                        Id = int.Parse(ds.Tables[0].Rows[0]["Id"].ToString()),
                        CategoryName = ds.Tables[0].Rows[0]["CategoryName"].ToString(),
                        CategoryDescription = ds.Tables[0].Rows[0]["CategoryDescription"].ToString(),
                        CategoryTitle = ds.Tables[0].Rows[0]["CategoryTitle"].ToString(),
                        CategoryKeywords = ds.Tables[0].Rows[0]["CategoryKeywords"].ToString(),
                        SequenceNo = int.Parse(ds.Tables[0].Rows[0]["SequenceNo"].ToString()),
                        Url = ds.Tables[0].Rows[0]["Url"].ToString(),
                        Heading = ds.Tables[0].Rows[0]["Heading"].ToString(),
                        imagepath = ds.Tables[0].Rows[0]["ImagePath"].ToString(),
                        CreatedOn = Convert.ToDateTime(ds.Tables[0].Rows[0]["CreatedOn"].ToString()),
                        CreatedBy = int.Parse(ds.Tables[0].Rows[0]["CreatedBy"].ToString()),
                        Title = ds.Tables[0].Rows[0]["Title"].ToString(),
                        Keywords = ds.Tables[0].Rows[0]["Keywords"].ToString(),
                        Technology = ds.Tables[0].Rows[0]["Technology"].ToString(),
                        CategoryHeading = ds.Tables[0].Rows[0]["CategoryHeading"].ToString(),
                        ImageSUrl = ds.Tables[0].Rows[0]["ImageSUrl"].ToString(),
                        ImageMUrl = ds.Tables[0].Rows[0]["ImageMUrl"].ToString(),
                        ImageLUrl = ds.Tables[0].Rows[0]["ImageLUrl"].ToString(),
                        MetaDescription = ds.Tables[0].Rows[0]["MetaDescription"].ToString(),
                        AuthorId = int.Parse(ds.Tables[0].Rows[0]["AuthorId"].ToString()),
                        CategoryId = int.Parse(ds.Tables[0].Rows[0]["CategoryId"].ToString()),
                        BlogViews = int.Parse(ds.Tables[0].Rows[0]["BlogViews"].ToString()),
                        AuthorDescription = ds.Tables[0].Rows[0]["AuthorDescription"].ToString(),
                        AuthorUrl = ds.Tables[0].Rows[0]["AuthorUrl"].ToString(),
                        AuthorName = ds.Tables[0].Rows[0]["AuthorName"].ToString(),
                        AuthorWebsite = ds.Tables[0].Rows[0]["AuthorWebsite"].ToString(),
                        Body = ds.Tables[0].Rows[0]["Body"].ToString(),
                        BlogUpdatedOn = String.IsNullOrEmpty(ds.Tables[0].Rows[0]["BlogUpdatedDate"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[0].Rows[0]["BlogUpdatedDate"]),
                        CategoryMetaTitle = ds.Tables[0].Rows[0]["CategoryMetaTitle"].ToString(),
                        MetaTitle = ds.Tables[0].Rows[0]["MetaTitle"].ToString(),
                        BottomContent = ds.Tables[0].Rows[0]["BottomContent"].ToString(),
                        ImageUrl = ds.Tables[0].Rows[0]["ImageUrl"].ToString()

                    };
                    string AuthorDetails = ds.Tables[0].Rows[0]["AuthorDetial"].ToString();
                    if (!string.IsNullOrEmpty(AuthorDetails))
                    {
                        model.blogAuthorDetialModel = string.IsNullOrEmpty(AuthorDetails) ? new BlogAuthorDetialModel() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<BlogAuthorDetialModel>>(AuthorDetails).FirstOrDefault();
                    }


                }
                catch (Exception ex)
                {
                    model = new BlogNewDetailModel();
                }
                if (ds.Tables[1].Rows.Count > 0)
                {

                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        try
                        {
                            BlogCommentModel1 modelComment = new BlogCommentModel1()
                            {
                                Id = int.Parse(ds.Tables[1].Rows[i]["Id"].ToString()),
                                Comment = ds.Tables[1].Rows[i]["Comment"].ToString(),
                                Name = ds.Tables[1].Rows[i]["Name"].ToString(),
                                EmailId = ds.Tables[1].Rows[i]["EmailId"].ToString(),
                                Website = ds.Tables[1].Rows[i]["Website"].ToString(),
                                BlogId = int.Parse(ds.Tables[i].Rows[0]["BlogId"].ToString()),
                                Reply = ds.Tables[1].Rows[i]["Reply"].ToString(),
                                ReplyBy = int.Parse(ds.Tables[1].Rows[i]["ReplyBy"].ToString()),
                                CommentId = int.Parse(ds.Tables[1].Rows[i]["CommentId"].ToString()),
                                CreatedOn = String.IsNullOrEmpty(ds.Tables[1].Rows[i]["EntryDate"].ToString()) ? DateTime.Now : Convert.ToDateTime(ds.Tables[1].Rows[i]["EntryDate"].ToString()),
                                CreatedBy = int.Parse(ds.Tables[1].Rows[i]["ReplyBy"].ToString())
                            };
                            modelCommentList.Add(modelComment);
                        }
                        catch
                        {

                        }
                    }
                }
                else
                {

                }


                // recent post
                if (ds.Tables[3].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        try
                        {
                            BlogRecentPostModel1 modelPost = new BlogRecentPostModel1()
                            {
                                Url = ds.Tables[3].Rows[i]["Url"].ToString(),
                                ImageSUrl = ds.Tables[3].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[3].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[3].Rows[i]["ImageLUrl"].ToString(),
                                Heading = ds.Tables[3].Rows[i]["Heading"].ToString(),
                                CategoryId = int.Parse(ds.Tables[3].Rows[i]["CategoryId"].ToString()),
                                CategoryName = ds.Tables[3].Rows[i]["CategoryName"].ToString(),
                                CategoryHeading = ds.Tables[3].Rows[i]["CategoryHeading"].ToString(),
                                MetaDescription = ds.Tables[3].Rows[i]["MetaDescription"].ToString(),
                            };
                            modelRecentPost.Add(modelPost);
                        }
                        catch
                        {

                        }
                    }
                }
                else
                {
                }

                //recent article
                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        try
                        {
                            BlogRecentPostModel1 modelArticle = new BlogRecentPostModel1()
                            {
                                Url = ds.Tables[2].Rows[i]["Url"].ToString(),
                                ImageSUrl = ds.Tables[2].Rows[i]["ImageSUrl"].ToString(),
                                ImageMUrl = ds.Tables[2].Rows[i]["ImageMUrl"].ToString(),
                                ImageLUrl = ds.Tables[2].Rows[i]["ImageLUrl"].ToString(),
                                Heading = ds.Tables[2].Rows[i]["Heading"].ToString(),
                                CategoryId = int.Parse(ds.Tables[2].Rows[i]["CategoryId"].ToString()),
                                CategoryName = ds.Tables[2].Rows[i]["CategoryName"].ToString(),
                                CategoryHeading = ds.Tables[2].Rows[i]["CategoryHeading"].ToString(),
                                MetaDescription = ds.Tables[2].Rows[i]["MetaDescription"].ToString(),
                            };
                            modelRecentArticle.Add(modelArticle);
                        }
                        catch
                        {

                        }
                    }
                }
                else
                {

                }


                //Blog Associated Course
                if (ds.Tables[4].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                    {
                        try
                        {
                            BlogAssociatedCourse modelAC = new BlogAssociatedCourse()
                            {
                                CId = ds.Tables[4].Rows[i]["CId"].ToString(),
                                Heading = ds.Tables[4].Rows[i]["Heading"].ToString(),
                                CName = ds.Tables[4].Rows[i]["CName"].ToString(),
                                CourseURL = ds.Tables[4].Rows[i]["CourseURL"].ToString(),
                                StDuration = ds.Tables[4].Rows[i]["StDuration"].ToString(),
                                CCode = ds.Tables[4].Rows[i]["CCode"].ToString(),
                                StDurationHour = String.IsNullOrEmpty(ds.Tables[4].Rows[i]["StDuration"].ToString()) ? "0" : (int.Parse(ds.Tables[4].Rows[i]["StDuration"].ToString()) * 8).ToString()
                            };

                            modelBlogAssociatedCourse.Add(modelAC);
                        }
                        catch
                        {

                        }
                    }
                }
                else
                {

                }

                //Blog Technology Course
                if (ds.Tables[5].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                    {
                        try
                        {
                            BlogTechModel modelTech = new BlogTechModel()
                            {
                                Id = Convert.ToInt32(ds.Tables[5].Rows[i]["Id"].ToString()),
                                TechName = ds.Tables[5].Rows[i]["TechName"].ToString(),
                                TechnologyName = ds.Tables[5].Rows[i]["TechnologyName"].ToString(),
                                CUrl = ds.Tables[5].Rows[i]["CUrl"].ToString(),

                            };

                            TechList.Add(modelTech);
                        }
                        catch (Exception ex)
                        {
                            var s = ex.Message;
                        }
                    }
                }





                if (modelCommentList == null)
                {
                    modelCommentList = new List<BlogCommentModel1>();
                }
                if (modelRecentArticle == null)
                {
                    modelRecentArticle = new List<BlogRecentPostModel1>();
                }
                if (modelRecentPost == null)
                {
                    modelRecentPost = new List<BlogRecentPostModel1>();
                }

                if (modelBlogAssociatedCourse == null)
                {
                    modelBlogAssociatedCourse = new List<BlogAssociatedCourse>();
                }
                if (TechList == null)
                {
                    TechList = new List<BlogTechModel>();
                }

                model.blogTechList = TechList;
                model.blogComment = modelCommentList;
                model.blogRecentArticle = modelRecentArticle;
                model.blogRecentPost = modelRecentPost;
                model.blogAssociatedCourse = modelBlogAssociatedCourse;

            }
            else
            {
                if (Response.StatusCode != 301)
                {
                    string rootUrl = Convert.ToString(WebConfigurationManager.AppSettings["rootUrl"]);
                    string newUrl = string.Empty;
                    var Redirection_301 = UnitOfWork.CourseMasterDB.tblCourseUrl301.Where(x => x.CurrentURL == "/blog/" + courseUrl).FirstOrDefault();
                    if (Redirection_301 != null)
                    {
                        newUrl = string.Concat(rootUrl, "blog/", Redirection_301.NewURL);
                        Response.StatusCode = 301;
                        Response.Status = "301 Moved Permanently";
                        Response.AppendHeader("Location", newUrl);
                        return RedirectPermanent(Redirection_301.NewURL);
                    }

                }
            }

            return View("Details", model);
        }


        [HttpGet, Route("blog/category/{categoryName}")]
        public ActionResult CategoryDetails(string categoryName)
        {
            // http://localhost:50406/blog/cisco-networking-trends
            return RedirectToAction("login", "account");
            List<BlogCategoryDetailModel> model = UnitOfWork.KoenigDB.GetBlogCategoryDetail(categoryName).Select(x => new BlogCategoryDetailModel()
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                CategoryDescription = x.CategoryDescription,
                CategoryTitle = x.CategoryTitle,
                CategoryKeywords = x.CategoryKeywords,
                SequenceNo = x.SequenceNo,
                Url = x.Url,
                Heading = x.Heading,
                imagepath = x.ImagePath,
                CreatedOn = x.CreatedOn,
                CreatedBy = x.CreatedBy,
                Title = x.Title,
                Keywords = x.Keywords,
                Technology = x.Technology,
                CategoryHeading = x.CategoryHeading,
                ImageSUrl = x.ImageSUrl,
                ImageMUrl = x.ImageMUrl,
                ImageLUrl = x.ImageLUrl,
                MetaDescription = x.MetaDescription,
                AuthorId = x.AuthorId,
                CategoryId = x.CategoryId,
                BlogViews = x.BlogViews,
                AuthorDescription = x.AuthorDescription,
                AuthorUrl = x.AuthorUrl,
                AuthorName = x.AuthorName,
                AuthorWebsite = x.AuthorWebsite,
                MetaTitle = x.MetaTitle,
                CategoryMetaTitle = x.CategoryMetaTitle
            }).ToList();

            return View("CategoryDetails", model);
        }


        [HttpPost, Route("blog/BlogComment")]
        public ActionResult BlogComment(string comment, string name, string emailid, string website, string id)
        {
            try
            {
                return RedirectToAction("login", "account");
                int id1 = 0;
                if (!String.IsNullOrEmpty(id))
                {
                    id1 = int.Parse(id);
                }
                var a = UnitOfWork.KoenigDB.InsertBlogComment(comment, name, emailid, website, id1);
                return Json(new { IsStatus = true, Message = "success" }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { IsStatus = false, Message = "failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet, Route("blog/RecentPost")]
        public ActionResult RecentPost(int cid)
        {
            try
            {
                return RedirectToAction("login", "account");
                List<BlogRecentPostModel> model = UnitOfWork.KoenigDB.GetBlogRecentPost1(cid).Select(x => new BlogRecentPostModel()
                {
                    Url = x.Url,
                    ImageSUrl = x.ImageSUrl,
                    ImageMUrl = x.ImageMUrl,
                    ImageLUrl = x.ImageLUrl,
                    Heading = x.Heading,
                    CategoryId = x.CategoryId,
                    CategoryName = x.CategoryName,
                    CategoryHeading = x.CategoryHeading,
                    MetaDescription = x.MetaDescription,
                }).ToList();

                return PartialView(@"~\Views\Blogs\_RecentPost.cshtml", model);
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_RecentPost.cshtml", new BlogRecentPostModel());
            }

        }

        [HttpGet, Route("blog/RelatedArticle")]
        public ActionResult RelatedArticle(int cid)
        {
            try
            {
                return RedirectToAction("login", "account");
                string categoryName = string.Empty;
                List<BlogRecentPostModel> model = UnitOfWork.KoenigDB.GetBlogRelatedArticle(cid).Select(x => new BlogRecentPostModel()
                {
                    Url = x.Url,
                    ImageSUrl = x.ImageSUrl,
                    ImageMUrl = x.ImageMUrl,
                    ImageLUrl = x.ImageLUrl,
                    Heading = x.Heading,
                    CategoryId = x.CategoryId,
                    CategoryName = x.CategoryName,
                    CategoryHeading = x.CategoryHeading,
                    MetaDescription = x.MetaDescription,
                }).ToList();
                return PartialView(@"~\Views\Blogs\_RelatedArticle.cshtml", model);
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_RelatedArticle.cshtml", new BlogRecentPostModel());
            }
        }

        [HttpGet, Route("blog/EnquiryForm")]
        public ActionResult EnquiryForm()
        {
            try
            {
                return RedirectToAction("login", "account");
                BlogEnquiryModel enq = new BlogEnquiryModel();

                string country = string.Empty;
                country = SelectHelper.GetCountryName().ToLower();

                if (String.IsNullOrEmpty(country))
                {
                    country = "india";
                }

                if (new string[] { "bangladesh", "bhutan", "burma (myanmar)", "burma", "sri lanka", "nepal", "myanmar", "india" }.Contains(country.ToLower()))
                {
                    country = "india";
                }

                country = country.Replace("%20", " ");

                if (country.ToLower() == "uk")
                {
                    country = "united kingdom";
                }
                else if (country.ToLower() == "nz")
                { country = "new zealand"; }
                else if (country.ToLower() == "us")
                { country = "united states"; }
                else if (country.ToLower() == "usa")
                { country = "united states"; }


                var CountryList = SelectHelper.ListCountry();

                var CountryId = CountryList.Where(x => x.Text.ToLower() == country.ToLower()).Select(x => x.Value).FirstOrDefault();
                if (!string.IsNullOrEmpty(CountryId))
                {
                    enq.CountryId = Convert.ToInt32(CountryId);
                }

                Koenig.Data.UnitOfWork _unitOfWork = new Koenig.Data.UnitOfWork();
                var continent = _unitOfWork.KoenigDB.MST_COUNTRY.Where(x => x.CountryName.Contains(country)).Select(x => x.Continent).FirstOrDefault();
                var Zone = SessionHelper.GetZoneByIdbyCountryName(country);
                var TimeZoneList = _unitOfWork.KoenigDB.tblTimeZoneAbbreviations.Select(x => new { x.Id, x.TimeZoneAbbreviation }).ToList();

                var cityName = Koenig.Web.Helpers.SelectHelper.GetCityName();

                enq.ListCity = SelectHelper.ListCity();
                var CityId = enq.ListCity.Where(x => x.Text == cityName).Select(x => x.Value).FirstOrDefault();

                enq.CityId = string.IsNullOrEmpty(CityId) == true ? 0 : Convert.ToInt32(CityId);
                enq.City = cityName;

                enq.Country = country.ToLower();
                enq.ListCountry = CountryList;
                enq.continent = continent;
                enq.ddlTimeZone = new SelectList(TimeZoneList, "Id", "TimeZoneAbbreviation");
                enq.ZoneId = Zone.ZoneById;

                return PartialView(@"~\Views\Blogs\_BlogEnquiryForm.cshtml", enq);
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_BlogEnquiryForm.cshtml", new EnquireModel());
            }
        }

        [ValidateAntiForgeryToken]

        //[CaptchaValidator(
        //   ErrorMessage = "Invalid input captcha.",
        //   RequiredMessage = "The captcha field is required.")]
        public ActionResult BlogEnquiryForm1(EnquireModel model, bool captchaValid = false)
        {
            bool IsStatus = false;
            try
            {
                return RedirectToAction("login", "account");
                if (model.CountryId != 93)
                {
                    this.ModelState.Remove("CityId");
                }

                captchaValid = true;  // set when capcha is on

                //  if (ModelState.IsValid)
                // {
                if (captchaValid)
                {
                    int CityId = model.CityId;
                    String City = model.City;

                    if (model.CountryId != 93)
                    {
                        CityId = 0;
                        City = "";
                    }

                    string gclid = "";
                    if (TempData["gclid"] != null)
                    {
                        gclid = "?" + Convert.ToString(TempData["gclid"]);
                        TempData.Keep("gclid");
                    }

                    string gclid_Session = "";
                    if (Session["gclid"] != null)
                    {
                        gclid_Session = " , " + Session["gclid"].ToString();
                    }

                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                    if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                    {
                        //if (model.VendorId == 0 && model.CourseId > 0)
                        //{
                        //    model.VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault() ?? 0;
                        //}
                        //LIVE var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(model.Name, model.Email, model.Phone, model.Country, pageurl, City, model.Remark, model.VendorId, model.TechId, model.CourseId, model.CountryId, CityId, model.IsCallBack, "", "");
                        // var a = UnitOfWork.KoenigDB.InsertIntoEnquiry(name, email, phone, country, "", city, remark, null, null, null, countryid, cityid, IsCallBack, "", "");
                    }

                    #region SendEmail

                    try
                    {
                        // LIVE SelectHelper.SendEnqurymail(pageurl, model.Name, model.Email, model.Phone, model.Country, City, model.Remark, model.TimeZone, model.IsCallBack);
                        IsStatus = true;
                    }
                    catch (Exception ex)
                    {
                        IsStatus = false;
                    }

                    #endregion

                    TempData["PhonNo"] = model.Phone;
                    TempData["Name"] = model.Name;

                    ModelState.Clear();
                    return RedirectToAction("Thankyou", "Home");
                    //return Json(new { IsStatus, Message = "success" }, JsonRequestBehavior.AllowGet);

                }
                // }
                // else
                // {
                //   return Json(new { IsStatus, Message = "failure" }, JsonRequestBehavior.AllowGet);
                // }
            }
            catch
            {
                return Json(new { IsStatus, Message = "Error: captcha is requred." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { IsStatus, Message = "Error: captcha is requred." }, JsonRequestBehavior.AllowGet);
        }


        // [HttpPost, Route("blog/BlogEnquiryForm")]
        public ActionResult BlogEnquiryForm(string name, string email, string phone, string city, string remark, string country, int countryid, int cityid, string IsCallBack)
        {
            bool IsStatus = false;
            int Id = 0;
            try
            {
                if (countryid != 93)
                {
                    this.ModelState.Remove("CityId");
                }

                bool captchaValid = true;  // set when capcha is on

                //  if (ModelState.IsValid)
                // {
                if (captchaValid)
                {
                    int CityId = cityid;
                    String City = city;

                    if (countryid != 93)
                    {
                        CityId = 0;
                        City = "";
                    }

                    string gclid = "";
                    if (TempData["gclid"] != null)
                    {
                        gclid = "?" + Convert.ToString(TempData["gclid"]);
                        TempData.Keep("gclid");
                    }

                    string gclid_Session = "";
                    if (Session["gclid"] != null)
                    {
                        gclid_Session = " , " + Session["gclid"].ToString();
                    }
                    bool IsCallback1 = false;
                    if (IsCallBack == "true")
                    {
                        IsCallback1 = true;
                    }
                    var pageurl = Request.UrlReferrer.ToString().TrimEnd('?') + gclid + gclid_Session;//GetCurrentUrl();
                    if ("https://www.koenig-solutions.com/microsoft-webinar".ToLower() != pageurl.ToLower())
                    {

                        string IsUrlReferrer = string.Empty;

                        if (Session["IsUrlReferrer"] != null)
                        {
                            IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                        }
                        var a = clsEnquiry.InsertIntoEnquiry_Result(name, email, phone, country, pageurl, city, remark, null, null, null, countryid, cityid, IsCallback1, IP, MacIp, 0);
                        IsStatus = a.IsVerified;
                        Id = a.SId;
                    }

                    #region SendEmail

                    try
                    {
                        if (IsStatus)
                        {
                            SelectHelper.SendEnqurymail(pageurl, name, email, phone, country, city, remark, "IST", IsCallback1, Id);
                            IsStatus = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        IsStatus = false;
                    }

                    #endregion

                    TempData["Name"] = name;
                    ModelState.Clear();
                    return Json(new { IsStatus, Message = "success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { IsStatus, Message = "failure" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new { IsStatus, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { IsStatus, Message = "Error: captcha is required." }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet, Route("blog/CommentList")]
        public ActionResult CommentList(string Id)
        {
            try
            {
                if (String.IsNullOrEmpty(Id))
                {
                    return PartialView(@"~\Views\Blogs\_BlogCommentList.cshtml", new BlogRecentPostModel());
                }
                else
                {
                    int id1 = int.Parse(Id);
                    List<BlogCommentModel> model = UnitOfWork.KoenigDB.GetBlogCommentDetail(id1).Select(x => new BlogCommentModel()
                    {
                        Id = x.Id,
                        Comment = x.Comment,
                        Name = x.Name,
                        EmailId = x.EmailId,
                        Website = x.Website,
                        BlogId = x.BlogId,
                        Reply = x.Reply,
                        ReplyBy = x.ReplyBy,
                        CommentId = x.CommentId,
                        CreatedOn = x.EntryDate,
                        CreatedBy = x.ReplyBy
                    }).ToList();
                    return PartialView(@"~\Views\Blogs\_BlogCommentList.cshtml", model);
                }
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_BlogCommentList.cshtml", new BlogRecentPostModel());
            }
        }


        //[HttpGet, Route("blog/GetAll")]
        //public ActionResult GetAll(string Id)
        //{
        //    try
        //    {
        //       DataTable dt = new DataTable();
        //        string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
        //        SqlConnection con = new SqlConnection(constring);
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "GetBlogDetailPageAllData";
        //        cmd.Parameters.AddWithValue("@blogId", Id);
        //        cmd.CommandTimeout = 0;
        //        SqlDataAdapter adp = new SqlDataAdapter(cmd);
        //        adp.Fill(dt);
        //        con.Close();

        //        if (String.IsNullOrEmpty(Id))
        //        {

        //        }
        //        else
        //        {

        //            return PartialView(@"~\Views\Blogs\_BlogCommentList.cshtml", model);
        //        }
        //    }
        //    catch
        //    {
        //        return PartialView(@"~\Views\Blogs\_BlogCommentList.cshtml", new BlogRecentPostModel());
        //    }
        //}



        [HttpGet, Route("blog/MostPopular")]
        public ActionResult MostPopular()
        {
            try
            {
                List<BlogCategoryModel> model = UnitOfWork.KoenigDB.GetBlogMostPopular().Select(x => new BlogCategoryModel()
                {
                    Id = x.Id,
                    CategoryName = x.CategoryName,
                    CategoryTitle = x.CategoryTitle,
                    CategoryKeywords = x.CategoryKeywords,
                    SequenceNo = x.SequenceNo,
                    Url = x.Url,
                    Heading = x.Heading,
                    imagepath = x.ImagePath,
                    CreatedOn = x.CreatedOn,
                    Title = x.Title,
                    CategoryHeading = x.CategoryHeading,
                    ImageSUrl = x.ImageSUrl,
                    ImageMUrl = x.ImageMUrl,
                    ImageLUrl = x.ImageLUrl,
                    MetaDescription = x.MetaDescription,
                    BlogViews = x.BlogView,
                    AuthorName = x.AuthorName
                }).ToList();

                return PartialView(@"~\Views\Blogs\_MostPopular.cshtml", model);
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_MostPopular.cshtml", new BlogCategoryModel());
            }
        }

        [HttpGet, Route("blog/LatestArticle")]
        public ActionResult LatestArticle()
        {
            try
            {
                List<BlogCategoryModel> model = UnitOfWork.KoenigDB.GetBlogLatestArticle1().Select(x => new BlogCategoryModel()
                {
                    Id = x.Id,
                    CategoryName = x.CategoryName,
                    CategoryDescription = x.CategoryDescription,
                    CategoryTitle = x.CategoryTitle,
                    CategoryKeywords = x.CategoryKeywords,
                    SequenceNo = x.SequenceNo,
                    Url = x.Url,
                    Heading = x.Heading,
                    imagepath = x.ImagePath,
                    CreatedOn = x.CreatedOn,
                    CreatedBy = x.CreatedBy,
                    Title = x.Title,
                    Keywords = x.Keywords,
                    Technology = x.Technology,
                    CategoryHeading = x.CategoryHeading,
                    ImageSUrl = x.ImageSUrl,
                    ImageMUrl = x.ImageMUrl,
                    ImageLUrl = x.ImageLUrl,
                    MetaDescription = x.MetaDescription,
                    AuthorId = x.AuthorId,
                    CategoryId = x.CategoryId,
                    BlogViews = x.BlogViews,
                    AuthorDescription = x.AuthorDescription,
                    AuthorUrl = x.AuthorUrl,
                    AuthorName = x.AuthorName,
                    AuthorWebsite = x.AuthorWebsite,
                    BlogCategoryUrl = x.CategoryUrl
                }).ToList();

                return PartialView(@"~\Views\Blogs\_LatestArticle.cshtml", model);
            }
            catch
            {
                return PartialView(@"~\Views\Blogs\_LatestArticle.cshtml", new BlogCategoryModel());
            }
        }

        [HttpGet, Route("blog/CategoryList")]
        public ActionResult CategoryList()
        {
            try
            {
                List<BlogCategoryModel> model = UnitOfWork.KoenigDB.GetBlogCategoryNameList1().Select(x => new BlogCategoryModel()
                {
                    Id = x.Id,
                    CategoryName = x.CategoryName,
                    CategoryTitle = x.CategoryTitle,
                    CategoryKeywords = x.CategoryKeywords,
                    SequenceNo = x.SequenceNo,
                    Url = x.Url,
                    Heading = x.Heading,
                    imagepath = x.ImagePath,
                    CreatedOn = x.CreatedOn,
                    Title = x.Title,
                    CategoryHeading = x.CategoryHeading,
                    ImageSUrl = x.ImageSUrl,
                    ImageMUrl = x.ImageMUrl,
                    ImageLUrl = x.ImageLUrl,
                    MetaDescription = x.MetaDescription,
                    AuthorName = x.AuthorName,
                    BlogCategoryUrl = x.CategoryUrl

                }).ToList();

                return PartialView(@"~\Views\Blogs\_BlogCategoryList.cshtml", model);
            }
            catch (Exception ex)
            {
                return PartialView(@"~\Views\Blogs\_BlogCategoryList.cshtml", new BlogCategoryModel());
            }
        }

        [HttpPost, Route("blog/Subscribe")]
        public ActionResult SubscribeUser(string sname, string semail)
        {
            try
            {
                if (String.IsNullOrEmpty(sname) || String.IsNullOrEmpty(semail))
                {
                    return Json("Username/Password Required", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    DataTable dt = new DataTable();
                    string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_Blog";
                    cmd.Parameters.AddWithValue("@type", 1);
                    cmd.Parameters.AddWithValue("@sName", sname);
                    cmd.Parameters.AddWithValue("@sEmailId", semail);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["result"].ToString() == "already")
                        {
                            return Json(new { IsStatus = "success", Message = "already" }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { IsStatus = "success", Message = "success" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        return Json(new { IsStatus = "failure", Message = "failure" }, JsonRequestBehavior.AllowGet);
                    }
                    // var model = UnitOfWork.KoenigDB.proc_Blog(1, sname, semail);                  
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsStatus = "failure", Message = "failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        // [Route("blog/unsubscribe/{url}")]
        public ActionResult unsubscribe(string url)
        {
            try
            {
                if (String.IsNullOrEmpty(url))
                {
                    TempData["Isvalid"] = "false";
                    return View("UnSubscribe");
                }
                else
                {
                    string decr = Decrypt(url);

                    string[] str = decr.Split('|');
                    string id1 = str[0].ToString();
                    string sname = str[1].ToString();
                    string semail = str[2].ToString();

                    TempData["sName"] = sname;

                    DataTable dt = new DataTable();
                    string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
                    SqlConnection con = new SqlConnection(constring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_Blog";
                    cmd.Parameters.AddWithValue("@type", 2);
                    cmd.Parameters.AddWithValue("@id", id1);
                    cmd.Parameters.AddWithValue("@sEmailId", semail);
                    cmd.CommandTimeout = 0;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(dt);
                    con.Close();

                    if (dt.Rows.Count > 0)
                    {

                    }
                    else
                    {

                    }
                    TempData["Isvalid"] = "true";
                    return View("UnSubscribe");

                    // var model = UnitOfWork.KoenigDB.proc_Blog(1, sname, semail);                  
                }
            }
            catch (Exception ex)
            {
                TempData["Isvalid"] = "error";
                return View("UnSubscribe");
            }
        }
        private string Decrypt(string textToDecrypt)
        {
            try
            {
                string ToReturn = "";
                string publickey = "68656@$%";
                string secretkey = "53668!@#";
                byte[] privatekeyByte = { };
                privatekeyByte = System.Text.Encoding.UTF8.GetBytes(secretkey);
                byte[] publickeybyte = { };
                publickeybyte = System.Text.Encoding.UTF8.GetBytes(publickey);
                MemoryStream ms = null;
                CryptoStream cs = null;
                byte[] inputbyteArray = new byte[textToDecrypt.Replace(" ", "+").Length];
                inputbyteArray = Convert.FromBase64String(textToDecrypt.Replace(" ", "+"));
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    ms = new MemoryStream();
                    cs = new CryptoStream(ms, des.CreateDecryptor(publickeybyte, privatekeyByte), CryptoStreamMode.Write);
                    cs.Write(inputbyteArray, 0, inputbyteArray.Length);
                    cs.FlushFinalBlock();
                    Encoding encoding = Encoding.UTF8;
                    ToReturn = encoding.GetString(ms.ToArray());
                }
                return ToReturn;
            }
            catch (Exception ae)
            {
                throw new Exception(ae.Message, ae.InnerException);
            }
        }

        //[HttpGet, Route("blog/BlogHeader")]
        //public ActionResult BlogHeader()
        //{
        //    try
        //    {
        //        List<BlogCategoryModel> model = UnitOfWork.KoenigDB.GetBlogHeaderData().Select(x => new BlogCategoryModel()
        //        {
        //            Id = x.Id,
        //            CategoryName = x.CategoryName,
        //            CategoryDescription = x.CategoryDescription,
        //            CategoryTitle = x.CategoryTitle,
        //            CategoryKeywords = x.CategoryKeywords,
        //            SequenceNo = x.SequenceNo,
        //            Url = x.Url,
        //            Heading = x.Heading,
        //            imagepath = x.ImagePath,
        //            CreatedOn = x.CreatedOn,
        //            CreatedBy = x.CreatedBy,
        //            Title = x.Title,
        //            Keywords = x.Keywords,
        //            Technology = x.Technology,
        //            CategoryHeading = x.CategoryHeading,
        //            ImageSUrl = x.ImageSUrl,
        //            ImageMUrl = x.ImageMUrl,
        //            ImageLUrl = x.ImageLUrl,
        //            MetaDescription = x.MetaDescription,
        //            AuthorId = x.AuthorId,
        //            CategoryId = x.CategoryId,
        //            BlogViews = x.BlogViews,
        //            AuthorDescription = x.AuthorDescription,
        //            AuthorUrl = x.AuthorUrl,
        //            AuthorName = x.AuthorName,
        //            AuthorWebsite = x.AuthorWebsite
        //        }).ToList();

        //        return PartialView(@"~\Views\Blogs\_BlogHeader.cshtml", model);
        //    }
        //    catch
        //    {
        //        return PartialView(@"~\Views\Blogs\_BlogHeader.cshtml", new BlogCategoryModel());
        //    }

        //}


        //[OutputCache(Duration = 6000)]
        public async Task<ActionResult> GeCoursAsync()
        {
            List<CourseViewModel> model = new List<CourseViewModel>();
            try
            {
                model = await FnCours_V1();
            }
            catch (Exception ex)
            {

            }
            return PartialView(@"~\Views\Blogs\_BlogTopPopularCourse.cshtml", model);
        }
        [NonAction]
        public async Task<List<CourseViewModel>> FnCours_V1()
        {
            List<CourseViewModel> model = (from c in UnitOfWork.CourseMasterDB.MST_Course
                                           orderby c.Frequency descending
                                           select new CourseViewModel
                                           {
                                               CId = c.CId,
                                               CCode = c.CCode,
                                               CName = c.CName,
                                               CourseURL = c.CourseURL.Replace(".aspx", ""),
                                               Frequency = c.Frequency,
                                               Heading = c.Heading
                                           }

               ).Take(5).AsQueryable().ToList();
            return model;
        }

        public async Task<ActionResult> GeTopVendorAsync()
        {
            List<VendorViewModel> model = new List<VendorViewModel>();
            try
            {
                model = await FnTopVendor_V1Async();
            }
            catch (Exception ex)
            {

            }
            return PartialView(@"~\Views\Blogs\_BlogTopPopularVendor.cshtml", model);
        }
        [NonAction]
        public async Task<List<VendorViewModel>> FnTopVendor_V1Async()
        {
            List<VendorViewModel> model = (from v in UnitOfWork.CourseMasterDB.MST_VENDOR
                                           join vc in UnitOfWork.CourseMasterDB.MST_CATEGOTY_LIST
                                        on v.VId equals vc.VendorId
                                           where vc.TechId == 0 && v.IsActive == true && v.VId != 57 && vc.IsActive == true
                                           && v.IsAuthorised != 2
                                           && vc.Id != 322
                                           orderby v.frequency descending
                                           select new VendorViewModel
                                           {
                                               Url = vc.CUrl,
                                               VId = v.VId,
                                               VName = v.VName,
                                               frequency = v.frequency,
                                               VLogoPath = v.VLogoPath
                                           }).Take(15).AsQueryable().ToList();
            return model;
        }

    }
}