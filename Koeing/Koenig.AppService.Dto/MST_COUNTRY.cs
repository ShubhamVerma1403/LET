using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    class MST_COUNTRY
    {
        public int CountryId { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string CountryDefination { get; set; }
        public Nullable<int> CountryOrder { get; set; }
        public string CountryIP { get; set; }
        public Nullable<bool> Status { get; set; }
        public string TimeZoneName { get; set; }
        public string OffsetValue { get; set; }
        public Nullable<int> CountryTelCode { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifyDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifyBy { get; set; }
        public string Flag { get; set; }
        public Nullable<bool> Visa { get; set; }
        public string Distance { get; set; }
        public string cLanguage { get; set; }
        public string cCurrency { get; set; }
        public string GeoName { get; set; }
        public string Continent { get; set; }
        public Nullable<int> CurrencyID { get; set; }
        public string StartDay { get; set; }
        public string IEAddress { get; set; }
        public Nullable<bool> VOA { get; set; }
        public Nullable<bool> VisaOnArrivalOut { get; set; }
        public string Greetings { get; set; }
        public Nullable<decimal> VisaCost { get; set; }
        public Nullable<int> VisaCurrency { get; set; }
        public Nullable<int> WHT { get; set; }
        public string country_code { get; set; }
        public string country_name { get; set; }
        public Nullable<int> CPR { get; set; }
        public Nullable<int> SizeOfPhoneNum { get; set; }
        public Nullable<int> TimeZoneId { get; set; }
    }
}
