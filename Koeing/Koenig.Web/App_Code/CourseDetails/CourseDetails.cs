using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class CourseDetails
{
    public CourseDetails()
    {
    }
    
    public static DataTable GetClientFeedback(int CId, String Type)
    {
        DataTable feedDt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", Type);
                cmd.Parameters.AddWithValue("@CId", CId);
                cmd.CommandText = "GetClientFeedbacks_Azure";
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(feedDt);
            }
        }
        return feedDt;
    }

    public static DataTable GetClientFeedbacksWithoutCheckStatus(int CId, String Type)
    {
        DataTable feedDt = new DataTable();
        //using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        //using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", Type);
                cmd.Parameters.AddWithValue("@CId", CId);
                cmd.CommandText = "GetClientFeedbacksWithoutCheckStatus_Azure";
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(feedDt);
            }
        }
        return feedDt;
    }

    public static String GetExamCode(int CId)
    {
        String Exam = null;
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand("GetExamByCourse", con))
            {
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CId", CId);
                cmd.CommandText = "GetExamByCourse";
                con.Open();
                object o = cmd.ExecuteScalar();
                if (o != null)
                {
                    Exam = o.ToString();
                }
                con.Close();
            }
        }
        return Exam;
    }

    public static DataTable GetTopic(int cid)
    {
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                DataTable Dt = new DataTable();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetChildTechnologyByCourseId";
                cmd.Parameters.AddWithValue("@cid", cid);
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(Dt);
                return Dt;
            }
        }
    }

    public static DataTable SummaryExperience(int Type, int EmpId, int VendorId, int Techid)
    {
        DataTable feedDt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", Type);
                cmd.Parameters.AddWithValue("@empcode", EmpId);
                cmd.Parameters.AddWithValue("@verdorId", VendorId);
                cmd.Parameters.AddWithValue("@techid", Techid);
                cmd.CommandText = "ProcGetAutoResume";
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(feedDt);
            }
        }
        return feedDt;
    }
}