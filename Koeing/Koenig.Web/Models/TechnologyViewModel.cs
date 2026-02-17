using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class TechnologyViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TechnologyUrl { get; set; }
        public decimal Frequency { get; set; }
    }
}