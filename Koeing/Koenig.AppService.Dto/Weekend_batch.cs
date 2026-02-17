using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class Weekend_batch
    {
        public int id { get; set; }
        public Nullable<int> course_id { get; set; }
        public Nullable<System.DateTime> start_date { get; set; }
        public Nullable<System.DateTime> end_date { get; set; }
        public Nullable<System.DateTime> inserted_on { get; set; }
        public Nullable<int> city { get; set; }
        public Nullable<int> lot { get; set; }
        public string remarks { get; set; }
        public Nullable<int> fully_booked { get; set; }
        public Nullable<int> for_assignment { get; set; }
    }
}
