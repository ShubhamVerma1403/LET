using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class SS_table_1
    {
        public Nullable<int> Course_id { get; set; }
        public Nullable<System.DateTime> Start_date { get; set; }
        public Nullable<System.DateTime> End_date { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public Nullable<int> PS { get; set; }
        public Nullable<int> cert_id { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> city { get; set; }
        public Nullable<bool> FullyBooked { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public int Id { get; set; }
    }
}
