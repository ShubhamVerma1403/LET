using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class LinkedInProfileModel
    {
        //public string localizedLastName { get; set; }
        //public ProfilePicture profilePicture { get; set; }
        public FirstName firstName { get; set; }
        public LastName lastName { get; set; }
        //public string id { get; set; }
        //public string localizedFirstName { get; set; }
    }

    public class ProfilePicture
    {
        public string displayImage { get; set; }
    }

    public class Localized
    {
        public string en_US { get; set; }
    }

    public class PreferredLocale
    {
        public string country { get; set; }
        public string language { get; set; }
    }

    public class FirstName
    {
        public Localized localized { get; set; }
        public PreferredLocale preferredLocale { get; set; }
    }
    public class LastName
    {
        public Localized localized { get; set; }
        public PreferredLocale preferredLocale { get; set; }
    }

    public class Handle
    {
        public string emailAddress { get; set; }
    }

    public class Element
    {
        [JsonProperty("handle~")]
        public Handle handle1 { get; set; }
        public string handle { get; set; }
    }

    public class LiEmailModel
    {
        public List<Element> elements { get; set; }
    }





}