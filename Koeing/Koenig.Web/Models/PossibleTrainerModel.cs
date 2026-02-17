using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class PossibleTrainerModel
    {
        public int TrainerId { get; set; }
        public int EmpId { get; set; }
        public string TrainerName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CourseId { get; set; }
    }
}