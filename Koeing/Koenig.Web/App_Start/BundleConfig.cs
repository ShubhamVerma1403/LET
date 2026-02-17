using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Optimization;

namespace Koenig.Web
{



    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            BundleTable.EnableOptimizations = true;
            BundleTable.Bundles.UseCdn = true;



            bundles.Add(new StyleBundle("~/bundles/layout-static-muzi").Include(
        "~/Content/style.css",
         "~/Content/muzi-course-css/bootstrap-muzi.css",
          "~/Content/muzi-course-css/font-awesome-muzi.css",
          "~/Content/lightbox.min.css",
          "~/Content/responsive.css"
    ));


            bundles.Add(new StyleBundle("~/bundles/muzi-vt-css").Include(
                      "~/Content/style-vt.css",
                     "~/Content/muzi-course-css/bootstrap-muzi.css",
                      "~/Content/muzi-course-css/font-awesome-muzi.css",
                      "~/Content/responsive-vt.css"
                 ));

            bundles.Add(new StyleBundle("~/bundles/aditya-css").Include(
                      "~/Content/styleaditya.css",
                     "~/Content/bootstrap/bootstrap.min.css",
                      "~/Content/font-awesome.min.css",
                      //"~/Content/ionicons/css/ionicons.min.css",
                      //"~/Content/lightbox.min.css",
                      "~/Content/responsiveaditya.css"
                 ));

            bundles.Add(new StyleBundle("~/bundles/course-css").Include(
                      "~/Content/style-course.css",
                     "~/Content/bootstrap/bootstrap.min.css",
                      "~/Content/font-awesome.min.css",
                      //"~/Content/ionicons/css/ionicons.min.css",
                      //"~/Content/lightbox.min.css",
                      "~/Content/responsive-course.css"
                 ));

            bundles.Add(new StyleBundle("~/bundles/vt-css").Include(
                      "~/Content/style-vt.css",
                     "~/Content/bootstrap/bootstrap.min.css",
                      "~/Content/font-awesome.min.css",
                      //"~/Content/ionicons/css/ionicons.min.css",
                      //"~/Content/lightbox.min.css",
                      "~/Content/responsive-vt.css"
                 ));

            bundles.Add(new StyleBundle("~/bundles/common-css").Include(
                      "~/Content/style.css",
                     "~/Content/bootstrap/bootstrap.min.css",
                     "~/Content/font-awesome.min.css",
                      //"~/Content/ionicons/css/ionicons.min.css",
                      "~/Content/lightbox.min.css",
                      "~/Content/responsive.css"
                 ));


            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                      "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                         //"~/Scripts/jquery-2.2.4.min.js",
                         //"~/Scripts/jquery.min.js",
                         "~/Scripts/bootstrap.min.js"
                      //,"~/Scripts/respond.js"
                      ));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap-course").Include(
                      //"~/Scripts/jquery-2.2.4.js",
                      //"~/Scripts/jquery.min.js",
                      "~/Scripts/bootstrap.min.js"
                      //,"~/Scripts/respond.js"
                      ));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));


            bundles.Add(new ScriptBundle("~/bundles/common-js").Include(
                "~/Scripts/modernizr-{version}.js",
               //"~/Scripts/jquery.unobtrusive-ajax.min.js",
               "~/Scripts/jquery-2.2.4.min.js",
                "~/Scripts/main.js",
                //"~/Scripts/jquery.unobtrusive-ajax.min.js",
                "~/Scripts/jqueryui/jquery-ui.min.js",
               //"~/Scripts/jquery.unobtrusive-ajax.min.js",
               "~/Scripts/jquery.bxslider.js",
                "~/Scripts/lightbox.min.js"
            //"~/Scripts/jquery-plugins/jquery.validate.js",
            //"~/Scripts/jquery-plugins/jquery.validate.unobtrusive.min.js",
            //"~/Scripts/jquery-plugins/jquery.validate.unobtrusive.bootstrap.js",
            //"~/Scripts/Autonumeric/autonumeric-{version}.js",
            //"~/Scripts/MicrosoftAjax.js",
            //"~/Scripts/MicrosoftMvcAjax.js",
            //"~/Scripts/bootstrap.min.js",
            //"~/Scripts/bootstrap-datepicker.js"
            ));

            bundles.Add(new ScriptBundle("~/bundles/common-js-course").Include(
                "~/Scripts/modernizr-{version}.js",
                //"~/Scripts/jquery-2.2.4.js",
                "~/Scripts/main.js"
            // "~/Scripts/jqueryui/jquery-ui.js"
            //  "~/Scripts/jquery-plugins/jquery.unobtrusive-ajax.min.js"
            // "~/Scripts/bootstrap.js",
            ));

            bundles.Add(new ScriptBundle("~/bundles/common-js-home").Include(
               //"~/Scripts/modernizr-{version}.js",
               //"~/Scripts/jquery-2.2.4.min.js",
               "~/Scripts/main.js",
               "~/Scripts/bootstrap.js",
               "~/Scripts/jqueryui/jquery-ui.min.js",
               "~/Scripts/jquery.unobtrusive-ajax.min.js"
           ));

            //        bundles.Add(new StyleBundle("~/bundles/layout-home-muzi").Include(
            //    "~/Content/muzi-home-css/styleaditya.css",
            //     "~/Content/muzi-home-css/bootstrap-muzi-home.css",
            //       "~/Content/muzi-home-css/font-awesome-muzi-home.css",
            //      "~/Content/muzi-home-css/responsiveaditya.css"
            //));




            bundles.Add(new StyleBundle("~/bundles/layout-home-muzi")
                 .Include("~/Content/muzi-home-css/styleaditya.css", new CssRewriteUrlTransform())
   .Include("~/Content/muzi-home-css/bootstrap-muzi-home.css", new CssRewriteUrlTransform())
   .Include("~/Content/muzi-home-css/font-awesome-muzi-home.css", new CssRewriteUrlTransform())
   .Include("~/Content/muzi-home-css/responsiveaditya.css", new CssRewriteUrlTransform()
                ));

            #region MyRegion
            //         var styles = new StyleBundle("~/bundles/layout-home-muzi")
            //.Include("~/Content/muzi-home-css/styleaditya.css", new CssRewriteUrlTransform())
            //.Include("~/Content/muzi-home-css/bootstrap-muzi-home.css", new CssRewriteUrlTransform())
            //.Include("~/Content/muzi-home-css/font-awesome-muzi-home.css", new CssRewriteUrlTransform())
            //.Include("~/Content/muzi-home-css/responsiveaditya.css", new CssRewriteUrlTransform());

            //         styles.Transforms.Insert(0, new StyleRelativePathTransform());
            //         styles.Orderer = new AsIsBundleOrderer();
            //         bundles.Add(styles);
            #endregion


            bundles.Add(new StyleBundle("~/bundles/course-css-new").Include(
                    "~/Content/style-course.css",
                     "~/Content/muzi-css/bootstrap-muzi.css",
                      "~/Content/muzi-css/font-awesome-muzi.css",
                      "~/Content/responsive-course.css"
                ));

            bundles.Add(new StyleBundle("~/bundles/layout-course-muzi").Include(
                    "~/Content/muzi-course-css/style-course.css",
                     "~/Content/muzi-course-css/bootstrap-muzi.css",
                      "~/Content/muzi-course-css/font-awesome-muzi.css",
                      "~/Content/muzi-course-css/responsive-course.css"
                ));
            bundles.Add(new ScriptBundle("~/bundles/DataTable").Include(
                   "~/Scripts/app/Comman/DataTable/jquery.dataTables.min.js",
                   "~/Scripts/app/Comman/DataTable/KoenigDataTables.js"

                       ));

            bundles.Add(new ScriptBundle("~/bundles/Layoutjs").Include(
                "~/Scripts/main.js",
               "~/Scripts/jquery.bxslider.js",
                "~/Scripts/lightbox.min.js"
            ));

            bundles.Add(new StyleBundle("~/bundles/indexcss").Include(
                "~/assets/newcss/bootstrap.min.css",
                 "~/assets/newcss/common.css",
                 "~/assets/newcss/menu-footer-style_v5.css"
               ));

            bundles.Add(new StyleBundle("~/bundles/vendorcss").Include(
               "~/assets/newcss/bootstrap.min.css",
                  "~/assets/newcss/common.css",
                   "~/assets/newcss/coursenew.css",
                    "~/assets/newcss/menu-footer-style_v5.css",
                       "~/assets/newcss/select2.min.css"
              ));

            bundles.Add(new Bundle("~/bundles/indexjs").Include(
               "~/assets_TC/js/jquery-3.6.0.min.js",
              //"~/assets/newjs/bootstrap.min.js",
              "~/assets/newjs/2.3.4-owl.carousel.min.js"
           ));

        }


    }

    public class StyleRelativePathTransform : IBundleTransform
    {
        private static Regex pattern = new Regex(@"url\s*\(\s*([""']?)([^:)]+)\1\s*\)", RegexOptions.IgnoreCase);

        public void Process(BundleContext context, BundleResponse response)
        {
            response.Content = string.Empty;

            foreach (BundleFile file in response.Files)
            {
                using (var reader = new StreamReader(file.VirtualFile.Open()))
                {
                    var contents = reader.ReadToEnd();
                    var matches = pattern.Matches(contents);

                    if (matches.Count > 0)
                    {
                        var directoryPath = VirtualPathUtility.GetDirectory(file.VirtualFile.VirtualPath);

                        foreach (Match match in matches)
                        {
                            var fileRelativePath = match.Groups[2].Value;
                            var fileVirtualPath = VirtualPathUtility.Combine(directoryPath, fileRelativePath);
                            var quote = match.Groups[1].Value;
                            var replace = String.Format("url({0}{1}{0})", quote, VirtualPathUtility.ToAbsolute(fileVirtualPath));

                            contents = contents.Replace(match.Groups[0].Value, replace);
                        }

                    }

                    response.Content = String.Format("{0}\r\n{1}", response.Content, contents);
                }
            }
        }
    }

    public class AsIsBundleOrderer : IBundleOrderer
    {
        public virtual IEnumerable<FileInfo> OrderFiles(BundleContext context, IEnumerable<FileInfo> files)
        {
            return files;
        }

        public IEnumerable<BundleFile> OrderFiles(BundleContext context, IEnumerable<BundleFile> files)
        {
            return files;
        }
    }
}