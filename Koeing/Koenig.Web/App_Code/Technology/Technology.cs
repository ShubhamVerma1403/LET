using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

    public class Technology
    {
    public Technology()
      {
      }

    public static DataTable GetTechnologyList()
    {
        DataTable feedDt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetTechnologyList";
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(feedDt);
            }
        }
        return feedDt;
    }


    public static DataTable GetTechnologyDetailsByUrl(string TechnologyURL)
    {
        DataTable feedDt = new DataTable();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetTechnologyDetailsByUrl";
                cmd.Parameters.AddWithValue("@TechnologyURL", TechnologyURL);
                con.Open();
                cmd.ExecuteNonQuery();
                SqlDataAdapter Da = new SqlDataAdapter();
                Da.SelectCommand = cmd;
                Da.Fill(feedDt);
            }
        }
        return feedDt;
    }


    public static bool proc_CheckGeAuthForVendor(int VId, int type,String country)
    {
        bool hideILOFMAT = false;
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "proc_CheckGeAuthForVendor";
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@VId", VId);
                    cmd.Parameters.AddWithValue("@country", country);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter Da = new SqlDataAdapter();
                    Da.SelectCommand = cmd;
                    Da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        if (Convert.ToInt32(dt.Rows[0]["VendorCount"]) > 0)
                        {
                            hideILOFMAT = true;
                        }
                    }
                }
            }
        }
        catch
        {

        }
        return hideILOFMAT;
    }

}

