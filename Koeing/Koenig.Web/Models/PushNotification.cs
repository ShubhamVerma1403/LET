using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using FirebaseAdmin;
using System.Threading.Tasks;
using System.Configuration;

namespace Koenig.Web.Models
{
    public class PushNotification
    {
        public PushNotification()
        {
            string credentialJSONPath = AppDomain.CurrentDomain.BaseDirectory + "\\assets\\dhanyaGoogle.json";
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(credentialJSONPath),
                });
            }
        }
        public string sendNotification(PushNotificationRequest request)
        {
            string response = "";
            try
            {
                if (!CheckDeviceToken(request.deviceTokenId))
                {
                    response = "Token doesn't exist";

                    return response;
                }

                FirebaseMessaging messaging = FirebaseMessaging.DefaultInstance;

                Notification n = new Notification();

                var message = new Message()
                {
                    Notification = new Notification()
                    {
                        Title = request.title,
                        Body = request.body
                    },
                    Data = request.notificationData,
                    Token = request.deviceTokenId
                };

                try
                {
                    var result = Task.Run(async () => await messaging.SendAsync(message)).GetAwaiter().GetResult();
                    return "Successfully Sent...";
                }
                catch (FirebaseMessagingException e)
                {
                    response = "Error..." + e.Message;
                }
            }
            catch (Exception ex)
            {
                response = "Error...." + ex.Message;
            }
            return response;
        }
        public bool CheckDeviceToken(string deviceToken)
        {
            bool result = false;
            SqlParameter[] p = new SqlParameter[2];
            p[0] = new SqlParameter("@Type", 2);
            p[1] = new SqlParameter("@deviceTokenId", deviceToken);
            DataTable dt = new DataTable();
            dt = ExecuteNonQuery("usp_PushNotification", p);
            if (dt.Rows.Count > 0)
            {
                result = (dt.Rows[0]["IsTokenExists"].ToString().Equals("true") ? true : false);
            }
            return result;
        }
        public static DataTable ExecuteNonQuery(string procName, SqlParameter[] sqlParameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(constring))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.Connection.Open();
                        cmd.CommandText = procName;
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (sqlParameters != null)
                        {
                            if (sqlParameters.Length > 0)
                            {
                                foreach (SqlParameter param in sqlParameters)
                                {
                                    cmd.Parameters.Add(param);
                                }
                            }
                        }
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex) { }
            return dt;
        }
        public void UpdateNotification(PushNotificationRequest request)
        {
            SqlParameter[] p = new SqlParameter[8];
            p[0] = new SqlParameter("@Type", 1);
            p[1] = new SqlParameter("@deviceTokenId", request.deviceTokenId);
            p[2] = new SqlParameter("@title", request.title);
            p[3] = new SqlParameter("@body", request.body);
            p[4] = new SqlParameter("@sentBy", request.payload.SearchUserIdBy);
            p[5] = new SqlParameter("@remark", request.Remarks);
            p[6] = new SqlParameter("@menuId", request.menuId);
            p[7] = new SqlParameter("@targetId", request.targetId);
            p[8] = new SqlParameter("@isFromLET", true);
            ExecuteNonQuery("usp_PushNotification", p);
        }
    }
}