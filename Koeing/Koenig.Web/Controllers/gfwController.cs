using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class gfwController : BaseController
    {
        // GET: gfw
        public ActionResult Index()
        {
            return View();
        }
        public class UserColumnData
        {
            public string column_name { get; set; }
            public string string_value { get; set; }
        }

        public class Example
        {
            public string lead_id { get; set; }
            public string form_id { get; set; }
            public IList<UserColumnData> user_column_data { get; set; }
            public string api_version { get; set; }
            public string google_key { get; set; }
        }

        public String gfw(Example obj)
        {
            String FullName="", Email="", Phone= "";

            for(int i=0;i<=obj.user_column_data.Count;i++)
            {
                if (obj.user_column_data[i].column_name == "Full Name")
                {
                    FullName = obj.user_column_data[i].string_value;
                }
                else if (obj.user_column_data[i].column_name=="User Email")
                {
                    Email = obj.user_column_data[i].string_value;
                }
                else if (obj.user_column_data[i].column_name=="User Phone")
                {
                    Phone = obj.user_column_data[i].string_value;
                }
            }

            var abcd = UnitOfWork.KoenigDB.SaveINGoolge(obj.lead_id, obj.form_id, FullName, Email, Phone).FirstOrDefault();


            return "200";
        }
    }
}