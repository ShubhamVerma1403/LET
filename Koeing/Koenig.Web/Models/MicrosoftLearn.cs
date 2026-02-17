using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class MicrosoftLearn
    {

    }
    public class AllPostedOfferings
    {
        public List<Result> results { get; set; }
        public int count { get; set; }
    }
    public class Result
    {
        public string id { get; set; }
        public string partnerName { get; set; }
        public string locale { get; set; }
        public Schedule schedule { get; set; }
        public string price { get; set; }
        public int seats { get; set; }
        public int seatsLeft { get; set; }
        public string location { get; set; }
        public string address { get; set; }
        public string partnerCheckoutUrl { get; set; }
        public string modality { get; set; }
    }
    public class Schedule
    {
        public string startDate { get; set; }
        public string timezone { get; set; }
        public List<Value> values { get; set; }
    }
    public class Value
    {
        public string date { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
    }

    public class Enrollment
    {
        public string userId { get; set; }
        public string offeringId { get; set; }
        public string status { get; set; }
    }

}