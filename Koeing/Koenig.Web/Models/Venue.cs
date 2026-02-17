using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class Venue
    {
        public int Id { get; set; }
        public int? SubdomainId { get; set; }
        public int? CityId { get; set; }
        public long? CorporateId { get; set; }
        public string CorporateName { get; set; }
        public string CityName { get; set; }
        public string SubDomainName { get; set; }
        public string URL { get; set; }
        public string WikipediaLink { get; set; }
        public string GlassdoorLink { get; set; }
        public string Address { get; set; }
        public string GoogleMaps { get; set; }
    }
}