using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Koenig.Web.Helpers
{
    public class clsCourseHelper
    {
        public static AutoFeeForSS3Model GetautoFeeForSS3(int CId, int CountryID)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@CountryID",CountryID),
               new SqlParameter("@Mode",1),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_New", param);
            return _AutoFeeForSS3Model;
        }
        public static AutoFeeForSS3Model GetautoFLFeeForSS3(int CId, int CountryID)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@CountryID",CountryID),
            };
            //var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_Fl_Course_Dynamic", param);
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_Fl_Course_Dynamic_with_Duble_FL_PerDayCost_Display_Fee", param);
            return _AutoFeeForSS3Model;
        }
        public static CurrenyWithDisplyFromSS3Model getCountryDetail(string country)
        {

            CurrenyWithDisplyFromSS3Model model = new CurrenyWithDisplyFromSS3Model();

            SqlParameter[] param = {

               new SqlParameter("@country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<CurrenyWithDisplyFromSS3Model>.ExecuteReaderList("proc_getCountryDetail", param);

            if (_AutoFeeForSS3Model != null)
            {
                model = _AutoFeeForSS3Model.FirstOrDefault();
                return model;

            }
            else { return model; }
        }
        public static GetBankId_Result GetBankId(string currency)
        {
            SqlParameter[] param = {
               new SqlParameter("@currency",currency),
               new SqlParameter("@CountryName","")
            };
            var Bank = Utility.clsExecuteReader<GetBankId_Result>.ExecuteReader("GetBankId", param);
            return Bank;
        }
        public static string GetConvertedPrice(string fromCurrency, string Amount, string ToCurrency)
        {
            SqlParameter[] param = {
               new SqlParameter("@CurrencyId",fromCurrency),
               new SqlParameter("@Amount",Amount.Replace(",","")),
               new SqlParameter("@ToCurrencyId",ToCurrency),
            };
            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice_V1", param);
            if (amt != null)
            {
                Amount = amt.PriceStraing.Replace(",", "");
            }
            return Amount;
        }
        public static string GetFlexiConvertedPrice(string fromCurrency, string Amount, string ToCurrency)
        {
            SqlParameter[] param = {
               new SqlParameter("@CurrencyId",fromCurrency),
               new SqlParameter("@Amount",Amount.Replace(",","")),
               new SqlParameter("@ToCurrencyId",ToCurrency),
            };
            var amt = Utility.clsExecuteReader<OneOnOnePriceConvert>.ExecuteReader("GetConvertedPrice_V2", param);
            if (amt != null)
            {
                Amount = amt.PriceStraing;
            }
            return Amount;
        }

        public static WebinarTableModel GetConvertedTime(DateTime Date, string Time, string TimeZone, string Country)
        {
            WebinarTableModel _webinarTableModel = new WebinarTableModel();

            System.Data.SqlClient.SqlParameter[] param = {
               new System.Data.SqlClient.SqlParameter("@date",Date),
               new System.Data.SqlClient.SqlParameter("@time",Time),
               new System.Data.SqlClient.SqlParameter("@source_time_zone",TimeZone),
               new System.Data.SqlClient.SqlParameter("@Country",Country)
            };

            _webinarTableModel = Utility.clsExecuteReader<WebinarTableModel>.ExecuteReaderList("GetConvertDateTime", param).FirstOrDefault();

            return _webinarTableModel;
        }
        public static AutoFeeForSS3Model GetautoFeeForSS3_Certification(int CId, string country)
        {
            SqlParameter[] param = {
               new SqlParameter("@Cid",CId),
               new SqlParameter("@Country",country),
            };
            var _AutoFeeForSS3Model = Utility.clsExecuteReader<AutoFeeForSS3Model>.ExecuteReader("proc_autoFeeForSS3_ForCertification", param);
            return _AutoFeeForSS3Model;
        }
    }
}