using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

using System.Web;
using System.Web.Mail;

namespace Koenig.Web.Models
{
    public class UserFeedbacks
    {
        public static string GetClientFeedbackSubmited(string ClientId,string UserFeedback)
        {
            string result = "Thanks for reaching us";
            SqlCommand cmd = GetCommand();
            cmd.CommandText = "[dbo].[sp_Insert_Client_Feedback]";
            cmd.Parameters.AddWithValue("@ClientId", Convert.ToInt32(ClientId));
            cmd.Parameters.AddWithValue("@IsHappy", Convert.ToInt32(UserFeedback));
           
                    int x = 0;
                    try
                    {
                        x = Convert.ToInt32(ExecuteNonQuery(cmd));
                    }
                    catch (Exception ex)
                    {
                        
                    }
            if (x > 0)
            {
                DataTable dt = getCCEDetails(ClientId);
                if (dt.Rows.Count > 0)
                {
                    sendMailToCCE(dt, UserFeedback);
                }
                result = "Thank you for your feedback";
            }
                   
             
            return result;
        }
        public static void sendMailToCCE(DataTable dtCCE, string UserFeedback)
        {
           

            string userfeed = (Convert.ToInt32(UserFeedback) == 1 ? "Happy." : "Unhappy.");
            
            try
            {
                MailMessage mail = new MailMessage();
                DataTable dt = GetEMail1_(dtCCE.Rows[0]["EmpCode"].ToString());
                if (dt.Rows.Count > 0)
                {
                    mail.Cc = dt.Rows[0]["ManagerEmail"].ToString() + ";";
                }
                mail.From = "sms@koenig-solutions.com;";
                mail.To = dtCCE.Rows[0]["CCEEmail"].ToString() + ";";
                mail.Bcc = "Anjali.maurya@koenig-solutions.com;";
                mail.Subject = dtCCE.Rows[0]["Email"].ToString() + "-click on " + userfeed;
                mail.Body = ".";
                mail.BodyFormat = MailFormat.Html;

                SmtpMail.Send(mail);
            }
            catch (Exception ex)
            {
                MailMessage mail = new MailMessage();

                mail.From = "facts@koenig-solutions.com;";
               
                mail.To = "Anjali.maurya@koenig-solutions.com;";
                mail.Subject = "error in "+dtCCE.Rows[0]["Email"].ToString() + "-click on " + userfeed;
                mail.Body = ex.Message.ToString();
                mail.BodyFormat = MailFormat.Html;
                try
                {
                    SmtpMail.Send(mail);
                }
                catch { }
            }
        }
        public static DataTable GetEMail1_(string EmpID)
        {
            using (SqlConnection con = GetAdminConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "proc_GetEMailIDofUser2";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@EmpID", EmpID);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            cmd.Connection.Close();
                            return dt;
                        }
                    }
                }
            }
        }
        static DataTable getCCEDetails(string stdid)
        {
            DataTable table = new DataTable();
            try
            {
               
                SqlCommand command = new SqlCommand();
                command.CommandTimeout = 0;
                command.CommandText = "[sp_getCCEdetailViaStdId]";
                command.Parameters.AddWithValue("@stdid", stdid);
                command.CommandType = CommandType.StoredProcedure;
                command.Connection = GetAdminConnection();
                SqlDataAdapter dataAdapter = new SqlDataAdapter();
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(table);
               
                return table;
            }
            catch (Exception ex)
            {
                return table;
            }
        }
        public static string ExecuteNonQuery(SqlCommand cmd)
        {
            string str = null;
            try
            {
                cmd.Connection.Open();
                str = cmd.ExecuteNonQuery().ToString();
            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
                cmd.Connection.Dispose();
            }
            return str;
        }
        public static SqlConnection GetAdminConnection()
        {
            string constring = "Server=172.22.50.1;Database=SMSKOENIGDBV2;uid=sa;pwd=K0enig@$Pa$$w.rd@#$;";
            SqlConnection con = new SqlConnection(constring);
            return con;
        }
        public static SqlCommand GetCommand()
        {
            string CS = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;
            SqlConnection con = new SqlConnection(CS);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            return cmd;
        }
    }
    public class FeedbackParam{
        public string Id { get; set; }
        public string Feedback { get; set; }

    }
}