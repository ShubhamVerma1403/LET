using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{

    public class SearchSiteModel
    {
        public List<SiteSearchModel> SiteSearchList { get; set; }
        
        [Required(ErrorMessage = "The Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }        
        public string Phone { get; set; }
        public string Remark { get; set; }
        public string CountryName { get; set; }
        public string SerachKey { get; set; }
    }
    public class SiteSearchModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public decimal Priority { get; set; }
        public decimal ord { get; set; }
        public decimal INDXVAL { get; set; }
        public string Url { get; set; }
        public int Type { get; set; }
        public string CourseIntro { get; set; }
    }

    public class SiteSearchKeyModel
    {
        public string correct_keyword { get; set; }
    }
}