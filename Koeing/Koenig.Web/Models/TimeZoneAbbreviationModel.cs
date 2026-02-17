using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class TimeZoneAbbreviationModel
    {
        public int Id { get; set; }
        public int? CountryId { get; set; }
        public string TimeZoneAbbreviation { get; set; }
        public string TimeZoneName { get; set; }
        public string CountryName { get; set; }

    }
}