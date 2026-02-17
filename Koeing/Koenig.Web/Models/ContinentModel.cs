using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ContinentModel
    {
        public static  List<ContinentListModel> ArchitectureList =
       new List<ContinentListModel>() { new ContinentListModel() { CountryName = "Asia",
                              CountryPhone = "3"}};
    }

    public class ContinentListModel
    {
        public string CountryName { get; set; }
        public string CountryPhone { get; set; }
    }
}