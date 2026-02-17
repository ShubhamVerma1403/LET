using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class LNK_COURSE_CERTIFICATION
    {
        public int CourseCertificationId { get; set; }
        public int CertificationId { get; set; }
        public int CourseId { get; set; }
        public Nullable<int> CourseOrder { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CratedOn { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }
}
