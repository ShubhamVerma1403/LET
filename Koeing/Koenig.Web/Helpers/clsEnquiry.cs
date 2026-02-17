using Koenig.Data;
using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Koenig.Web.Helpers
{
    public class clsEnquiry
    {
        private static readonly UnitOfWork _unitOfWork = new UnitOfWork();

        public static void InsertIntoEnquiry(string Name, string Email, string Phone, string Country, string pageurl, string City, string remark, int? VendorId, int? techId, int? Cid, int CountryId, int CityId, bool IsCallBack, string IP, string MacIp, int FormId)
        {
            string IsUrlReferrer = string.Empty;

            if (HttpContext.Current.Session["gclid"] == null)
            {
                if (HttpContext.Current.Session["IsNotGclid"] == null)
                {
                    pageurl = pageurl + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                }
            }


            if (HttpContext.Current.Session["IsUrlReferrer"] != null)
            {
                IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
            }
            if (Verified(Name, Phone, Country, City, remark, Email, 0, pageurl, IP))
            {
                //var a =  _unitOfWork.KoenigDB.InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--");
                var a = InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--");
            }
        }


        public static InsertIntoEnquiry InsertIntoEnquiry_Result(string Name, string Email, string Phone, string Country, string pageurl, string City, string remark, int? VendorId, int? techId, int? Cid, int CountryId, int CityId, bool IsCallBack, string IP, string MacIp, int? FormId, int? PrimaryLanguage=2, int? flag = 0)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            if (HttpContext.Current.Session["gclid"] == null)
            {
                if (HttpContext.Current.Session["IsNotGclid"] != null)
                {
                    pageurl = pageurl + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                    // pageurl =  Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                }
            }
            if (FormId > 0)
            {
                if (Verified(Name, Phone, Country, City, remark, Email, FormId ?? 0, pageurl, IP))
                {
                    try
                    {
                        if (Country != null && Country.ToLower() != "india")
                        {
                            City = "";
                        }
                    }
                    catch (Exception)
                    {

                    }
                    string IsUrlReferrer = string.Empty;
                    if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                    {
                        IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                    }

                    //result = _unitOfWork.KoenigDB.InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--").Select(x => new InsertIntoEnquiry { Id = x.Id, IsVerified = true }).FirstOrDefault();

                    result = InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--", PrimaryLanguage,flag);
                }
                else
                {
                    result.IsVerified = false;
                }
            }
            else
            {
                string IsUrlReferrer = string.Empty;
                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }
                if (Verified(Name, Phone, Country, City, remark, Email, FormId ?? 0, pageurl, IP))
                {
                    try
                    {
                        //result = _unitOfWork.KoenigDB.InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--").Select(x => new InsertIntoEnquiry { Id = x.Id, IsVerified = true }).FirstOrDefault();
                        result = InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--",flag);
                    }
                    catch (Exception d)
                    {

                        var ss = d.Message;
                    }

                }

            }

            return result;
        }
        public static InsertIntoEnquiry InsertIntoEnquiry_Result2(string Name, string Email, string Phone, string Country, string pageurl, string City, string remark, int? VendorId, int? techId, int? Cid, int CountryId, int CityId, bool IsCallBack, string IP, string MacIp, int? FormId, string FromForm = "",int IsAnulaFlexi=0)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            if (HttpContext.Current.Session["gclid"] == null)
            {
                if (HttpContext.Current.Session["IsNotGclid"] != null)
                {
                    pageurl = pageurl + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);

                }
            }
            if (FormId > 0)
            {
                if (Verified(Name, Phone, Country, City, remark, Email, FormId ?? 0, pageurl, IP))
                {
                    try
                    {
                        if (Country.ToLower() != "india")
                        {
                            City = "";
                        }
                    }
                    catch (Exception)
                    {

                    }
                    string IsUrlReferrer = string.Empty;
                    if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                    {
                        IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                    }

                  

                    result = InsertIntoEnquiry2(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--", FromForm, IsAnulaFlexi);
                }
                else
                {
                    result.IsVerified = false;
                }
            }
            else
            {
                string IsUrlReferrer = string.Empty;
                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }
                if (Verified(Name, Phone, Country, City, remark, Email, FormId ?? 0, pageurl, IP))
                {
                    try
                    {
                        //result = _unitOfWork.KoenigDB.InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--").Select(x => new InsertIntoEnquiry { Id = x.Id, IsVerified = true }).FirstOrDefault();
                        result = InsertIntoEnquiry2(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--", FromForm);
                    }
                    catch (Exception d)
                    {

                        var ss = d.Message;
                    }

                }

            }

            return result;
        }
        public static InsertIntoEnquiry InsertIntoEnquiryq_Result(string Name, string Email, string Phone, string Country, string pageurl, string City, string remark, int? VendorId, int? techId, int? Cid, int CountryId, int CityId, bool IsCallBack, string IP, string MacIp, int? FormId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            if (HttpContext.Current.Session["gclid"] == null)
            {
                if (HttpContext.Current.Session["IsNotGclid"] != null)
                {
                    pageurl = pageurl + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                }
            }
            try
            {
                string IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                result = InsertIntoEnquiry(Name, Email, Phone, Country, pageurl, City, remark, VendorId, techId, Cid, CountryId, CityId, IsCallBack, IP, MacIp, IsUrlReferrer, "--");
            }
            catch (Exception d)
            {


            }

            return result;
        }
        public static void AddMailBody(tblEnqueryMail model)
        {
            try
            { 
                sendemail(model);
            }
            catch (Exception ex)
            {


            }
        }
        public static bool Verified(string Name, string Phone, string Country, string City, string Remark, string EmailId, int FormId, string PageUrl, string IP)
        {
            bool IsVerified = true;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["Phone"] = Phone;
            HttpContext.Current.Session["EmailId"] = EmailId;
            try
            {
                //using (SqlConnection con = GetSMSConnection2())
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        City = string.IsNullOrEmpty(City) ? Country : City;
                        Phone = string.IsNullOrEmpty(Phone) ? "--" : Phone;
                        Remark = string.IsNullOrEmpty(Remark) ? "--" : Remark;

                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "GetTrackEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@EmailId", EmailId);
                        cmd.Parameters.AddWithValue("@Country", Country);
                        cmd.Parameters.AddWithValue("@City", City);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@FormId", FormId);
                        cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                        cmd.Parameters.AddWithValue("@IP", IP);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                IsVerified = reader.GetBoolean(0);

                            }
                        }
                        con.Close();
                    }

                }
            }
            catch (Exception ex)
            {
                IsVerified = false;

            }
            return IsVerified;
        }

        public static InsertIntoEnquiry InsertIntoEnquiry(string name, string emailid, string phone, string countryid, string pageURL, string locationid, string remarks, int? vendorId, int? techId, int? cId, int? country_ID, int? cityID, bool? isCallBack, string iP, string macIP, string urlReferrer, string phoneWorng,int? PrimaryLanguage=2,int? flag=0)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                //using (SqlConnection con = GetSMSConnection2())
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertIntoEnquiry";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@emailid", emailid);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@countryid", countryid);
                        cmd.Parameters.AddWithValue("@pageURL", pageURL);
                        cmd.Parameters.AddWithValue("@locationid", locationid);
                        cmd.Parameters.AddWithValue("@remarks", remarks);
                        cmd.Parameters.AddWithValue("@vendorId", vendorId);
                        cmd.Parameters.AddWithValue("@techId", techId);
                        cmd.Parameters.AddWithValue("@cId", cId);
                        cmd.Parameters.AddWithValue("@country_ID", country_ID);
                        cmd.Parameters.AddWithValue("@cityID", cityID);
                        cmd.Parameters.AddWithValue("@isCallBack", isCallBack);
                        cmd.Parameters.AddWithValue("@iP", iP);
                        cmd.Parameters.AddWithValue("@macIP", macIP);
                        cmd.Parameters.AddWithValue("@urlReferrer", urlReferrer);
                        cmd.Parameters.AddWithValue("@phoneWorng", phoneWorng);
                        cmd.Parameters.AddWithValue("@PrimaryLanguage", PrimaryLanguage);
                        cmd.Parameters.AddWithValue("@flag", flag);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Id = reader.GetInt32(0);
                                result.Id = reader.GetInt32(1);
                                result.SId = reader.GetInt32(2);


                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
            return result;
        }
        public static InsertIntoEnquiry InsertIntoEnquiry2(string name, string emailid, string phone, string countryid, string pageURL, string locationid, string remarks, int? vendorId, int? techId, int? cId, int? country_ID, int? cityID, bool? isCallBack, string iP, string macIP, string urlReferrer, string phoneWorng, string FromForm = "", int IsAnulaFlexi=0)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                //using (SqlConnection con = GetSMSConnection2())
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertIntoEnquiry2";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@emailid", emailid);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@countryid", countryid);
                        cmd.Parameters.AddWithValue("@pageURL", pageURL);
                        cmd.Parameters.AddWithValue("@locationid", locationid);
                        cmd.Parameters.AddWithValue("@remarks", remarks);
                        cmd.Parameters.AddWithValue("@vendorId", vendorId);
                        cmd.Parameters.AddWithValue("@techId", techId);
                        cmd.Parameters.AddWithValue("@cId", cId);
                        cmd.Parameters.AddWithValue("@country_ID", country_ID);
                        cmd.Parameters.AddWithValue("@cityID", cityID);
                        cmd.Parameters.AddWithValue("@isCallBack", isCallBack);
                        cmd.Parameters.AddWithValue("@iP", iP);
                        cmd.Parameters.AddWithValue("@macIP", macIP);
                        cmd.Parameters.AddWithValue("@urlReferrer", urlReferrer);
                        cmd.Parameters.AddWithValue("@phoneWorng", phoneWorng);
                        cmd.Parameters.AddWithValue("@FromForm", FromForm);
                        cmd.Parameters.AddWithValue("@IsAnulaFlexi", IsAnulaFlexi);
                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Id = reader.GetInt32(0);
                                result.Id = reader.GetInt32(1);
                                result.SId = reader.GetInt32(2);

                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);

            }
            return result;
        }
        public static int InsertIntoWebinar(int @StId, string Email, string Name, string phone, string Country, int CountryID, string URL, string City, string remarks, int CityId, int WebinarID,string Source)
        {
            int Id = 0;
            try
            {
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "UpdateWebinar";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@StId", StId);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Country", Country);
                        cmd.Parameters.AddWithValue("@CountryID", CountryID);
                        cmd.Parameters.AddWithValue("@URL", URL);
                        cmd.Parameters.AddWithValue("@City", City);
                        cmd.Parameters.AddWithValue("@Remark", remarks);
                        cmd.Parameters.AddWithValue("@CityId", CityId);
                        cmd.Parameters.AddWithValue("@WebinarID", WebinarID);
                        cmd.Parameters.AddWithValue("@Source", Source);
                        // cmd.ExecuteNonQuery();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Id = reader.GetInt32(0);

                            }
                        }
                        con.Close();
                    }

                }


            }
            catch (Exception ex)
            {


            }
            return Id;
        }
        public static InsertIntoEnquiry InsertIntoStudent(string name, string emailid, string countryid)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertIntoStudent";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@emailid", emailid);
                        cmd.Parameters.AddWithValue("@countryid", countryid);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                result.SId = reader.GetInt32(0);

                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
            return result;
        }
        public static InsertIntoEnquiry InsertIntoEnquiryNewsLetter(string emailid, string countryid, string PageURL, string IP)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                string IsUrlReferrer = "";
                if (HttpContext.Current.Session["gclid"] == null)
                {
                    if (HttpContext.Current.Session["IsNotGclid"] != null)
                    {
                        PageURL = PageURL + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                        // pageurl =  Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                    }
                }
                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertIntoEnqueryNewsLetter";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@emailid", emailid);
                        cmd.Parameters.AddWithValue("@countryid", countryid);
                        cmd.Parameters.AddWithValue("@PageURL", PageURL);
                        cmd.Parameters.AddWithValue("@IP", IP);
                        cmd.Parameters.AddWithValue("@UrlReferrer", IsUrlReferrer);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
            return result;
        }
        public static void sendemail(tblEnqueryMail model)
        {
            using (SqlConnection con = GetSMSConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "sp_AddEnqueryMail";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@EnqueryId", model.EnqueryId);
                    cmd.Parameters.AddWithValue("@ToEmail", model.ToEmail);
                    cmd.Parameters.AddWithValue("@Subject", model.Subject);
                    cmd.Parameters.AddWithValue("@MailBody", model.MailBody);
                    cmd.Parameters.AddWithValue("@CcEmail", model.CcEmail);
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();


                }
            }
        }

        public static void AdNewdMailBody(tblEnqueryMail model)
        {
            try
            {
                //using (var db = new KoeingEntities())
                //{
                //    db.tblEnqueryMails.Add(model);
                //    db.SaveChanges();
                //}
                Newsendemail(model);
            }
            catch (Exception ex)
            {


            }
        }
        public static void Newsendemail(tblEnqueryMail model)
        {
            using (SqlConnection con = GetSMSConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "sp_AddEnqueryNewMail";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@EnqueryId", model.EnqueryId);
                    cmd.Parameters.AddWithValue("@ToEmail", model.ToEmail);
                    cmd.Parameters.AddWithValue("@Subject", model.Subject);
                    cmd.Parameters.AddWithValue("@MailBody", model.MailBody);
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();


                }
            }
        }
        public static void UpdateFormType(int Id, int? FormType = 25)
        {
            using (SqlConnection con = GetSMSConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "UpdateFormType";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@Id", Id);
                    cmd.Parameters.AddWithValue("@FormType", FormType);
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();


                }
            }
        }
        public static SqlConnection GetSMSConnection()
        {

            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

            SqlConnection con = new SqlConnection(constring);
            return con;
        }

        public static void InsertHiring(int jonId, string name, string emailId, string mobileNo, string skill, int currSalary, int expectedSalary, int relevantExp, string currentLocation, int noticePeriod, string resume, string LinkdenProfile, string PageUrl)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                //using (SqlConnection con = GetSMSConnection2())
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "Proc_InsertHiring";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@jonId", jonId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@emailId", emailId);
                        cmd.Parameters.AddWithValue("@mobileNo", mobileNo);
                        cmd.Parameters.AddWithValue("@skill", skill);
                        cmd.Parameters.AddWithValue("@currSalary", currSalary);
                        cmd.Parameters.AddWithValue("@expectedSalary", expectedSalary);
                        cmd.Parameters.AddWithValue("@relevantExp", relevantExp);
                        cmd.Parameters.AddWithValue("@currentLocation", currentLocation);
                        cmd.Parameters.AddWithValue("@noticePeriod", noticePeriod);
                        cmd.Parameters.AddWithValue("@resume", resume);
                        cmd.Parameters.AddWithValue("@LinkdenProfile", LinkdenProfile);
                        cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
        }
        public static void InsertHiring_ButtomEnquery(string name, string emailId, string mobileNo, string Resume, string Remarks, string Country, string City, string PageUrl)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                //using (SqlConnection con = GetSMSConnection2())
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "Proc_InsertHiring";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@EmailId", emailId);
                        cmd.Parameters.AddWithValue("@MobileNo", mobileNo);
                        cmd.Parameters.AddWithValue("@Resume", Resume);
                        cmd.Parameters.AddWithValue("@Remarks", @Remarks);
                        cmd.Parameters.AddWithValue("@Country", Country);
                        cmd.Parameters.AddWithValue("@City", City);
                        cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
        }
        public static void InfoGCLReference(string ReferenceNumber, string GCLId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                AzureWhatsappReference(ReferenceNumber, GCLId);
                string IsUrlReferrer = string.Empty;
                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }
                if (HttpContext.Current.Session["gclid"] == null)
                {
                    if (HttpContext.Current.Session["IsNotGclid"] != null)
                    {
                        GCLId = GCLId + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                    }
                }
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertInfoGCLReference";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ReferenceNumber", ReferenceNumber);
                        cmd.Parameters.AddWithValue("@GCLId", GCLId);
                        cmd.Parameters.AddWithValue("@UrlReferrer", IsUrlReferrer);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }
        }
        public static void WhatsappReference(string ReferenceNumber, string GCLId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            string IsUrlReferrer = string.Empty;
            try
            {
                AzureWhatsappReference(ReferenceNumber, GCLId);


                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }
                if (HttpContext.Current.Session["gclid"] == null)
                {
                    if (HttpContext.Current.Session["IsNotGclid"] != null)
                    {
                        GCLId = GCLId + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                    }
                }
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertwhatsappReference";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ReferenceNumber", ReferenceNumber);
                        cmd.Parameters.AddWithValue("@GCLId", GCLId);
                        cmd.Parameters.AddWithValue("@UrlReferrer", IsUrlReferrer);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                string body = "IsUrlReferrer " + IsUrlReferrer + " ReferenceNumber :" + ReferenceNumber;
                MailUtility.gclWhatAppMail(body);
                result.IsVerified = false;

            }
        }

        public static void AzureWhatsappReference(string ReferenceNumber, string GCLId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            string IsUrlReferrer = string.Empty;
            try
            {

                if (HttpContext.Current.Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(HttpContext.Current.Session["IsUrlReferrer"]);
                }
                if (HttpContext.Current.Session["gclid"] == null)
                {
                    if (HttpContext.Current.Session["IsNotGclid"] != null)
                    {
                        GCLId = GCLId + " , " + Convert.ToString(HttpContext.Current.Session["IsNotGclid"]);
                    }
                }
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertwhatsappReference";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ReferenceNumber", ReferenceNumber);
                        cmd.Parameters.AddWithValue("@GCLId", GCLId);
                        cmd.Parameters.AddWithValue("@UrlReferrer", IsUrlReferrer);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                string body = "IsUrlReferrer " + IsUrlReferrer + " ReferenceNumber :" + ReferenceNumber;
                MailUtility.gclWhatAppMail(body);
                result.IsVerified = false;

            }
        }

        public static void FAQClickTrack(int PageId, string PageType, int PageTypeId, string FAQId, string IP, string CountryName,string Question="", string Answer="",string FAQType="")
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {


                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "FAQClickTrack";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PageId", PageId);
                        cmd.Parameters.AddWithValue("@PageType", PageType);
                        cmd.Parameters.AddWithValue("@PageTypeId", PageTypeId);
                        cmd.Parameters.AddWithValue("@FAQId", FAQId);
                        cmd.Parameters.AddWithValue("@IP", IP);
                        cmd.Parameters.AddWithValue("@CountryName", CountryName);
                        cmd.Parameters.AddWithValue("@Question", Question);
                        cmd.Parameters.AddWithValue("@Answer", Answer);
                        cmd.Parameters.AddWithValue("@FAQType", FAQType);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {

                result.IsVerified = false;

            }
        }
        public static InsertIntoEnquiry InsertSubDomainESI(string Name, string Email, string Phone, string CollegeName, string Remark, string CourseName, int CourseId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertIntoEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@CollegeName", CollegeName);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@CourseId", CourseId);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry InsertSubDomainESIAWS(string Name, string Email, string Phone, string CompanyName, string CourseName, int CourseId,bool isCertification,string ScheduleDate)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertIntoAWSEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@CompanyName", CompanyName);                    
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@CourseId", CourseId);
                        cmd.Parameters.AddWithValue("@IsCertification", isCertification);
                        cmd.Parameters.AddWithValue("@ScheduleDate", isCertification);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry InsertEventIndiaIntoEnquery(string Name, string Email, string Phone, string Remark, string CourseName, int CourseId, DateTime StartDate, DateTime EndDate)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertEventIndiaIntoEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@CourseId", CourseId);
                        cmd.Parameters.AddWithValue("@StartDate", StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", EndDate);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry InsertMicrosoftBusinessApplication(string Name, string Email, string Phone, string Country, string CompanyName, string TrackName, string Remark)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        // Remark = Remark + " _ Country" + Country;
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertMicrosoftBusinessApplication";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@TrackName", TrackName);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry InsertEOFYData(string Name, string Email, string Phone, string Country, string Offer, string Remark)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        Remark = Remark + " _Country" + Country;
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertEOFYData";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Offer", Offer);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry InsertEOFY(int Id,string Name, string Email, string Phone, string Country, string Remark)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                       
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertEOFY";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);                        
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@country", Country);
                        cmd.Parameters.AddWithValue("@Id", Id);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry Insertawswinterpricefreeze(string Name, string Email, string Phone, string Country, string Offer, string Remark)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        Remark = Remark + " _Country" + Country;
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "Insertawswinterpricefreeze";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Offer", Offer);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry Insertmicrosoftmcpp(string Name, string Email, string Phone, string Remark,string Competency,string Participants,string CountryName)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "Insertmicrosoftmcpp";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Competency", Competency);
                        cmd.Parameters.AddWithValue("@Participants", Participants);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CountryName", CountryName);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry Insertmicrosoftmcppuk(string Name, string Email, string Phone, string Remark, string Competency, string Participants, string CountryName,int SubDomainId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {

                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "Insertmicrosoftmcppuk";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Competency", Competency);
                        cmd.Parameters.AddWithValue("@Participants", Participants);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CountryName", CountryName);
                        cmd.Parameters.AddWithValue("@SubDomainId", SubDomainId);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry InsertVelocityDay(string Name, string Email, string Phone, string Remark, string CountryName)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {

                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertVelocityDay";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone); 
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CountryName", CountryName); 
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry InsertAzureFundamentals(string Name, string Email, string Phone, string CollegeName, string Remark, string CourseName, int CourseId, int SubDomainId, DateTime StartDate, DateTime EndDate, string VirtualId)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "AzureFundamentalsInsertIntoEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@CollegeName", CollegeName);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@CourseId", CourseId);
                        cmd.Parameters.AddWithValue("@SubDomainId", SubDomainId);
                        cmd.Parameters.AddWithValue("@StartDate", StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", EndDate);
                        cmd.Parameters.AddWithValue("@VirtualId", VirtualId);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static AzureFundamentalsEntityModel InsertAzureFundamentalsUpdate(string VirtualId)
        {
            AzureFundamentalsEntityModel result = new AzureFundamentalsEntityModel();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "AzureFundamentalsInsertIntoEnqueryUpdate";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@VirtualId", VirtualId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Name = reader.GetString(0);
                                result.Email = reader.GetString(1);
                                result.SubDomainId = reader.GetInt32(2);

                            }
                        }
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry FlexiCardEntry(ILORecordingEnquireModel model)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();
            TempHoldFlexiCardEntry(model);
            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "proc_Auto_Flexi_Card_Enery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CType", "Course");
                        cmd.Parameters.AddWithValue("@Type", 1);
                        cmd.Parameters.AddWithValue("@CourseId ", model.CourseId);
                        cmd.Parameters.AddWithValue("@ClientId", model.SId);
                        cmd.Parameters.AddWithValue("@NoOfParticipants", 1);
                        cmd.Parameters.AddWithValue("@Mode", model.Mode);
                        cmd.Parameters.AddWithValue("@CoursewareType", model.CoursewareType);
                        cmd.Parameters.AddWithValue("@TrainingDays", model.TrainingDays);
                        cmd.Parameters.AddWithValue("@TDays", model.TDays);
                        cmd.Parameters.AddWithValue("@Track", model.Track);
                        cmd.Parameters.AddWithValue("@CurrecyId", model.CurrecyId);
                        cmd.Parameters.AddWithValue("@FeePerPax", model.FeePerPax);
                        cmd.Parameters.AddWithValue("@NetRevenuePerPax", model.NetRevenuePerPax);
                        cmd.Parameters.AddWithValue("@TrainingCost", model.TrainingCost);
                        cmd.Parameters.AddWithValue("@CreatedBy", 1547);
                        cmd.Parameters.AddWithValue("@ClientType", model.ClientType);
                        cmd.Parameters.AddWithValue("@ServiceTex", model.ServiceTex);
                        cmd.Parameters.AddWithValue("@TotalFee", model.TotalFee);
                        cmd.Parameters.AddWithValue("@TotalNR", model.TotalNR);
                        cmd.Parameters.AddWithValue("@dc_charges", model.dc_charges);
                        cmd.Parameters.AddWithValue("@remarks", "Flexi purchage by website");
                        cmd.Parameters.AddWithValue("@TotalFeeWhiteout", model.TotalFeeWhiteout);
                        if (model.Mode != 21)
                        {
                            if (model.Mode == 10)
                            {
                                cmd.Parameters.AddWithValue("@CW_Type", model.CWId);

                            }
                            if (model.Mode == 18)
                            {
                                cmd.Parameters.AddWithValue("@DC_Type", model.DCId);
                            }

                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@CW_Type", model.CWId);
                            cmd.Parameters.AddWithValue("@DC_Type", model.DCId);

                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int SCID = reader.GetInt32(0);
                                int QuotationId = reader.GetInt32(1);
                                FlexiAutoCardMail(model, SCID, QuotationId);
                                result.SCID = SCID;
                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);

            }

            return result;

        }
        public static LeadTimeResult getLeadTimeToBook(int CourseId)
        {
            LeadTimeResult result = new LeadTimeResult();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "getLeadTimeToBook";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Cid", CourseId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.CWLeadTimeToBook = reader.GetInt32(0);
                                result.DCLeadTimeToBook = reader.GetInt32(1);
                            }
                        }
                        con.Close();
                    }

                }


            }
            catch (Exception ex)
            {

                MailUtility.ExceptionMail(ex);

            }

            return result;

        }

        public static InsertIntoEnquiry QubitsCardEntry(QubitsTestRegisterModel model)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "proc_Auto_Flexi_Card_Enery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CType", "Course");
                        cmd.Parameters.AddWithValue("@Type", 1);
                        cmd.Parameters.AddWithValue("@CourseId ", model.CourseId);
                        cmd.Parameters.AddWithValue("@ClientId", model.SId);
                        cmd.Parameters.AddWithValue("@NoOfParticipants", 1);
                        cmd.Parameters.AddWithValue("@Mode", model.Mode);
                        cmd.Parameters.AddWithValue("@TrainingDays", model.TrainingDays);
                        cmd.Parameters.AddWithValue("@TDays", model.TDays);
                        cmd.Parameters.AddWithValue("@Track", model.Track);
                        cmd.Parameters.AddWithValue("@CurrecyId", model.CurrecyId);
                        cmd.Parameters.AddWithValue("@FeePerPax", model.FeePerPax);
                        cmd.Parameters.AddWithValue("@NetRevenuePerPax", model.NetRevenuePerPax);
                        cmd.Parameters.AddWithValue("@TrainingCost", model.TrainingCost);
                        cmd.Parameters.AddWithValue("@CreatedBy", 1547);
                        //cmd.Parameters.AddWithValue("@CreatedBy", 99);
                        cmd.Parameters.AddWithValue("@ClientType", model.ClientType);
                        cmd.Parameters.AddWithValue("@ServiceTex", model.ServiceTex);
                        cmd.Parameters.AddWithValue("@TotalFee", model.TotalFee);
                        cmd.Parameters.AddWithValue("@TotalNR", model.TotalNR);
                        cmd.Parameters.AddWithValue("@remarks", "Qubits purchage by website");
                        cmd.Parameters.AddWithValue("@DeveloperRemarks", "From  Webiste Qubits");
                        cmd.Parameters.AddWithValue("@TotalFeeWhiteout", model.TotalFeeWhiteout);


                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int SCID = reader.GetInt32(0);
                                int QuotationId = reader.GetInt32(1);
                                //  FlexiAutoCardMail(model, SCID, QuotationId);
                                result.SCID = SCID;
                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);

            }

            return result;

        }
        public static void TempHoldFlexiCardEntry(ILORecordingEnquireModel model)
        {


            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "proc_Auto_Flexi_Card_Enery_tempBack";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CType", "Course");
                        cmd.Parameters.AddWithValue("@Type", 1);
                        cmd.Parameters.AddWithValue("@CourseId ", model.CourseId);
                        cmd.Parameters.AddWithValue("@ClientId", model.SId);
                        cmd.Parameters.AddWithValue("@NoOfParticipants", 1);
                        cmd.Parameters.AddWithValue("@Mode", model.Mode);
                        cmd.Parameters.AddWithValue("@CoursewareType", model.CoursewareType);
                        cmd.Parameters.AddWithValue("@TrainingDays", model.TrainingDays);
                        cmd.Parameters.AddWithValue("@TDays", model.TDays);
                        cmd.Parameters.AddWithValue("@Track", model.Track);
                        cmd.Parameters.AddWithValue("@CurrecyId", model.CurrecyId);
                        cmd.Parameters.AddWithValue("@FeePerPax", model.FeePerPax);
                        cmd.Parameters.AddWithValue("@NetRevenuePerPax", model.NetRevenuePerPax);
                        cmd.Parameters.AddWithValue("@TrainingCost", model.TrainingCost);
                        cmd.Parameters.AddWithValue("@CreatedBy", 1547);
                        cmd.Parameters.AddWithValue("@ClientType", model.ClientType);
                        cmd.Parameters.AddWithValue("@ServiceTex", model.ServiceTex);
                        cmd.Parameters.AddWithValue("@TotalFee", model.TotalFee);
                        cmd.Parameters.AddWithValue("@TotalNR", model.TotalNR);
                        cmd.Parameters.AddWithValue("@dc_charges", model.dc_charges);
                        cmd.Parameters.AddWithValue("@remarks", "Flexi purchage by website");
                        cmd.Parameters.AddWithValue("@TotalFeeWhiteout", model.TotalFeeWhiteout);
                        cmd.Parameters.AddWithValue("@CW_Type", model.CWId);
                        cmd.Parameters.AddWithValue("@DC_Type", model.DCId);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                }


            }
            catch (Exception ex)
            {

                MailUtility.ExceptionMail(ex);

            }



        }
        public static void InsertSearchTrack(string Keyword, int SelectionType, int Type, int QuestionId, string IP,string UrlReferrer=null)
        {

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {

                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertSearchTrack";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Keyword", Keyword);
                        cmd.Parameters.AddWithValue("@SelectionType", SelectionType);
                        cmd.Parameters.AddWithValue("@Type", Type);
                        cmd.Parameters.AddWithValue("@QuestionId", QuestionId);
                        cmd.Parameters.AddWithValue("@IP", IP);
                        cmd.Parameters.AddWithValue("@UrlReferrer", UrlReferrer);
                        cmd.ExecuteNonQuery();
                        con.Close();

                    }

                }

            }
            catch (Exception ex)
            {

                MailUtility.ExceptionMail(ex);
            }


        }

        public static void InsertMenuTrack(int CourseId, int Type, string IP)
        {

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {

                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "InsertMenuClickTrack";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CourseId", CourseId); 
                        cmd.Parameters.AddWithValue("@Type", Type); 
                        cmd.Parameters.AddWithValue("@IPAddress", IP); 
                        cmd.ExecuteNonQuery();
                        con.Close();

                    }

                }

            }
            catch (Exception ex)
            {

                MailUtility.ExceptionMail(ex);
            }


        }
        public static void FlexiAutoCardMail(ILORecordingEnquireModel model, int SCID, int QuotationId)
        {
            DataTable dt2 = getCreatedBatchDetails(110, QuotationId);

            string Body = "";

            if (model.AssignmentId > 0)
            {
                Body = "<html><head></head><body><table width='750' border='0' cellspacing='0' cellpadding='0' style='background: #f3f3f3 none repeat scroll 0 0; border: 1px solid #e2e2e2; padding: 10px 24px;'><tr> <td> Hi All, <br/> SCID(" + SCID.ToString() + ") Released for recorded session of  " + model.CourseName + " & <span style='color: #28a745'>Assignment id is already updated in course master</span>.<br/><br/> ";
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    Body = Body + "Inclusion : CW Type - " + dt2.Rows[0]["Q_CW_Type"].ToString() + ", DC Type - " + dt2.Rows[0]["Q_DCType"].ToString() + "";
                }
                Body = Body + "</td> </tr> </table></body></html>";
            }
            else
            {
                Body = "<html><head></head><body><table width='750' border='0' cellspacing='0' cellpadding='0' style='background: #f3f3f3 none repeat scroll 0 0; border: 1px solid #e2e2e2; padding: 10px 24px;'><tr> <td> Hi All, <br/> SCID(" + SCID.ToString() + ") Released for recorded session of  " + model.CourseName + " Please  update assignment ID in Course master and Edited Video Link in RMS<br/><br/>";
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    Body = Body + "Inclusion : CW Type - " + dt2.Rows[0]["Q_CW_Type"].ToString() + ", DC Type - " + dt2.Rows[0]["Q_DCType"].ToString() + "";
                }
                Body = Body + "</td> </tr> </table></body></html>";
            }

            MailUtility.SCFlexiSendEmail("Released SC for recorded session", Body);


        }

        public static DataTable getCreatedBatchDetails(int type, int iCertId)
        {
            using (SqlConnection con = GetSMSConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "proc_PriceCalculator";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@CertId", iCertId);
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        con.Close();
                        return dt;
                    }
                }
            }
        }

        public static InsertIntoEnquiry InsertEEDSHiring(string name, string emailId, string mobileNo, string Country, string City, string Qualification, string resume, string BatchNo, string PageUrl)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "AddCodidateHiring";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@Email", emailId);
                        cmd.Parameters.AddWithValue("@Phone", mobileNo);
                        cmd.Parameters.AddWithValue("@Country", Country);
                        cmd.Parameters.AddWithValue("@City", City);
                        cmd.Parameters.AddWithValue("@Qualification", Qualification);
                        cmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                        cmd.Parameters.AddWithValue("@ResumePath", resume);
                        cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                        //cmd.ExecuteNonQuery();
                        //con.Close();

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.SId = reader.GetInt32(0);                              

                            }
                        }
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;

            }

            return result;
        }

        public static InsertIntoEnquiry InserIntoAwsEmpower(string Name, string Email, string Remark)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "proc_InserIntoAwsEmpower";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Description", Remark);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        //public static InsertIntoEnquiry InserIntoMicroTrainig(string Name, string Email,string Phone,string Country,string CompanyName,string CertificationVoucher,string BatchId, string Remark)
        public static InsertIntoEnquiry InserIntoMicroTrainig(string Name, string Email, string Phone, string Country, string CompanyName, string BatchId, string Remark, DateTime StartDate, string NominatedName, string NominatedEmail, string Nominatedby)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "proc_InserIntoMicroTrainig";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Country", Country);
                        cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                        //cmd.Parameters.AddWithValue("@CertificationVoucher", CertificationVoucher);
                        cmd.Parameters.AddWithValue("@BatchId", BatchId);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@StartDate", StartDate);
                        //-------------------//
                        cmd.Parameters.AddWithValue("@NominatedName", NominatedName);
                        cmd.Parameters.AddWithValue("@NominatedEmail", NominatedEmail);
                        cmd.Parameters.AddWithValue("@Nominatedby", Nominatedby);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        public static InsertIntoEnquiry InsertTechCallComment(clsCommentModel model)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {
                
                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "InsertTechCallComment";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Comment", model.Comment);
                        cmd.Parameters.AddWithValue("@TechCallId", model.TechCallId);
                        cmd.Parameters.AddWithValue("@QuestionId", model.QuestionId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Id = reader.GetInt32(0);
                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);

            }
            return result;
        }
        public static InsertIntoEnquiry UpdateTechCallComment(clsReplyCommentModel model)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {


                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "UpdateTechCallComment";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Comment", model.Comment); 
                        cmd.Parameters.AddWithValue("@QuestionId", model.QuestionId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Id = reader.GetInt32(0);
                            }
                        }
                        con.Close();
                    }

                }

                result.IsVerified = true;
            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);

            }
            return result;
        }

        public static InsertIntoEnquiry InsertAwsAcceleration(string Name, string Email, string Phone, string CompanyName, string Remark, string CourseName, int CourseId, DateTime StartDate, DateTime EndDate, string time)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "AwsAccelerationInsertIntoEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@CourseId", CourseId);
                        cmd.Parameters.AddWithValue("@SubDomainId", 32);
                        cmd.Parameters.AddWithValue("@StartDate", StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", EndDate);
                        cmd.Parameters.AddWithValue("@schedule", time);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }
        public static InsertIntoEnquiry InsertKoenigAustralia(string Name, string Email, string Phone,string Remark, string CourseName,int did)
        {
            InsertIntoEnquiry result = new InsertIntoEnquiry();

            try
            {

                using (SqlConnection con = GetSMSConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "KoenigAustraliaInsertIntoEnquery";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Phone", Phone);                        
                        cmd.Parameters.AddWithValue("@Remark", Remark);
                     
                        cmd.Parameters.AddWithValue("@CourseName", CourseName);
                        cmd.Parameters.AddWithValue("@DomainId", did);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        result.IsVerified = true;
                    }

                }

            }
            catch (Exception ex)
            {
                result.IsVerified = false;
                MailUtility.ExceptionMail(ex);
            }

            return result;
        }

        //public static SqlConnection GetSMSConnection2()
        //{

        //    string constring = ConfigurationManager.ConnectionStrings["AdminConStr2"].ConnectionString;

        //    SqlConnection con = new SqlConnection(constring);
        //    return con;
        //}

        public static bool UpdateEnquiryRemarks(string remark, string developerRemark, int enquiryId)
        {
            using (SqlConnection con = GetSMSConnection())
            {
                con.Open();
                int rows = 0;
                string updateQuery = "UPDATE Enquiry SET remarks = @remarks, DeveloperRemarks = @DeveloperRemarks WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@remarks", remark);
                    cmd.Parameters.AddWithValue("@DeveloperRemarks", developerRemark);
                    cmd.Parameters.AddWithValue("@ID", enquiryId);
                    rows = cmd.ExecuteNonQuery();
                }
                con.Close();
                return rows > 0;
            }
        }

    }

    public class InsertIntoEnquiry
    {
        public int? Id { get; set; }
        public bool IsVerified { get; set; }
        public int SId { get; set; }
        public int SCID { get; set; }
        public int QuotationId { get; set; }

    }
    public class LeadTimeResult
    {
        public int CWLeadTimeToBook { get; set; }
        public int DCLeadTimeToBook { get; set; }

    }
    public class AzureFundamentalsEntityModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsVerified { get; set; }
        public int SubDomainId { get; set; }

    }


}