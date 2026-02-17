using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
   public class tblMrgOpportCours
    {
        public int Id { get; set; }
        public Nullable<int> CourseId { get; set; }
        public Nullable<System.DateTime> CourseSDate { get; set; }
        public Nullable<System.DateTime> CourseEDate { get; set; }
        public Nullable<int> Duration { get; set; }
        public string LocationName { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public bool FullyBooked { get; set; }
    }
}
