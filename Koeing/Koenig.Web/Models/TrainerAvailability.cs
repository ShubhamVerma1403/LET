using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class TrainerAvailability
    {
        public int TrainerId { get; set; }
        public string DATE { get; set; }
        public string ASType { get; set; }
        public string time_slot { get; set; }
    }
}