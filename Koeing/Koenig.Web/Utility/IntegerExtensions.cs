using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;







public static class HtmlExtensions
{
    public static string RemoveHtmlTag(this HtmlHelper helper, string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            //string sample = "<a href=\"http://test.com\">LoremIpsum.Net</a> is.";
            string re = @"<a [^>]+>(.*?)<\/a>(.*?)";
            //var sample1 = Regex.Replace(sample, re, "$1");
            //sample = Regex.Replace(sample, re, "$2");

           // input = Regex.Replace(input, "(<style.+?</style>)|(<script.+?</script>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
           // input = Regex.Replace(input, "(<img.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            //input = Regex.Replace(input, "(<o:.+?</o:.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            //input = Regex.Replace(input, "<!--.+?-->", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            //input = Regex.Replace(input, "class=.+?>", ">", RegexOptions.IgnoreCase | RegexOptions.Singleline); 
            return Regex.Replace(input, re, "$1");
        }
        else
            return "";
        //return String.Format("<label for='{0}'>{1}</label>", target, text);
    }
    public static string RemoveHtmlStyleTag(this HtmlHelper helper, string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            string sample = "<a href=\"http://test.com\">LoremIpsum.Net</a> is.";
            string re = @"<a [^>]+>(.*?)<\/a>(.*?)";
            //var sample1 = Regex.Replace(sample, re, "$1");
            //var sssample = Regex.Replace(sample, re, "$2");

            input = Regex.Replace(input, "(<style.+?</style>)|(<script.+?</script>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "(<span.+?</span>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "(<img.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "(<o:.+?</o:.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "<!--.+?-->", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "class=.+?>", ">", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            var newstring = Regex.Replace(input, re, "$1");
            newstring = Regex.Replace(newstring, "<.*?>", String.Empty);
            //return Regex.Replace(input, re, "$1");
            string noHTML = Regex.Replace(newstring, @"<[^>]+>|&nbsp;", "").Trim();
            string noHTMLNormalised = Regex.Replace(noHTML, @"\s{2,}", " ");
            return noHTMLNormalised;
        }
        else
            return "";
        //return String.Format("<label for='{0}'>{1}</label>", target, text);
    }
    public static string NewRemoveHtmlTag(string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            string sample = "<a href=\"http://test.com\">LoremIpsum.Net</a> is.";
            string re = @"<a [^>]+>(.*?)<\/a>(.*?)";
            var sample1 = Regex.Replace(sample, re, "$1");
            var sssample = Regex.Replace(sample, re, "$2");

            input = Regex.Replace(input, "(<style.+?</style>)|(<script.+?</script>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "(<img.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "(<o:.+?</o:.+?>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "<!--.+?-->", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            input = Regex.Replace(input, "class=.+?>", ">", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            var newstring = Regex.Replace(input, re, "$1");
            newstring = Regex.Replace(newstring, "<.*?>", String.Empty);
            //return Regex.Replace(input, re, "$1");
            string noHTML = Regex.Replace(newstring, @"<[^>]+>|&nbsp;", "").Trim();
            string noHTMLNormalised = Regex.Replace(noHTML, @"\s{2,}", " ");
            return noHTMLNormalised;
        }
        else
            return "";
        //return String.Format("<label for='{0}'>{1}</label>", target, text);
    }
    public static string RemoveStyleCss(System.Web.UI.HtmlTextWriterStyle key, string input)
    {
        return "";
    }

}

namespace Koenig.Web.Models
{

    public static class IntegerExtensions
    {
        /// <summary>
        /// converts an integer to its ordinal representation
        /// </summary>
        public static String AsOrdinal(this Int32 number)
        {
            if (number < 0)
                throw new ArgumentOutOfRangeException("number");

            var work = number.ToString("n0");

            var modOf100 = number % 100;

            if (modOf100 == 11 || modOf100 == 12 || modOf100 == 13)
                return work + "th";

            switch (number % 10)
            {
                case 1:
                    work += "st"; break;
                case 2:
                    work += "nd"; break;
                case 3:
                    work += "rd"; break;
                default:
                    work += "th"; break;
            }

            return work;
        }
        public static string RemoveHtmlTag(this HtmlHelper helper, string target, string text)
        {
            return String.Format("<label for='{0}'>{1}</label>", target, text);
        }
    }

    public static class HtmlExtensions
    {
        public static string RemoveHtmlTag(this HtmlHelper helper, string input)
        {
            if (!string.IsNullOrEmpty(input))
                return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", String.Empty);
            else
                return "";
            //return String.Format("<label for='{0}'>{1}</label>", target, text);
        }
    }
    public class CustomDateProvider : IFormatProvider, ICustomFormatter
    {
        public object GetFormat(Type formatType)
        {
            if (formatType == typeof(ICustomFormatter))
                return this;

            return null;
        }

        public string Format(string format, object arg, IFormatProvider formatProvider)
        {
            if (!(arg is DateTime)) throw new NotSupportedException();

            var dt = (DateTime)arg;

            string suffix;

            if (new[] { 11, 12, 13 }.Contains(dt.Day))
            {
                suffix = "th";
            }
            else if (dt.Day % 10 == 1)
            {
                suffix = "st";
            }
            else if (dt.Day % 10 == 2)
            {
                suffix = "nd";
            }
            else if (dt.Day % 10 == 3)
            {
                suffix = "rd";
            }
            else
            {
                suffix = "th";
            }

            return string.Format("{1}{2} {0:MMM} {0:yyyy}", arg, dt.Day, suffix);
        }
    }


}