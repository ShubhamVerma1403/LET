using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;

namespace Koenig.Web.Utility
{
    public class clsExecuteReader<T> where T : new()
    {
        public static T ExecuteReader(string exec, params object[] parameters)
        {
            using (var dbContext = new KoeingEntities())
            {
                //using (var conn = new SqlConnection(dbContext.Database.Connection.ConnectionString))
                using (var conn = new SqlConnection(GetSMSConnection1()))
                {
                    using (var command = new SqlCommand(exec, conn))
                    {
                        conn.Open();
                        command.Parameters.AddRange(parameters);
                        command.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                T data = reader.MapToSingle<T>();
                                return data;
                            }
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }
        
        
        //public static string GetSMSConnection()
        //{

        //    string constring = ConfigurationManager.ConnectionStrings["AdminConStr2"].ConnectionString;

        //   // SqlConnection con = new SqlConnection(constring);
        //    return constring;
        //}
        public static string GetSMSConnection1()
        {

            string constring = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString; 
            return constring;
        }
        public static T ExecuteReader_new(string exec, params object[] parameters)
        {
            using (var dbContext = new KoeingEntities())
            {
                using (var conn = new SqlConnection(GetSMSConnection1()))
                {
                    using (var command = new SqlCommand(exec, conn))
                    {
                        conn.Open();
                        command.Parameters.AddRange(parameters);
                        command.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                T data = reader.MapToSingle<T>();
                                return data;
                            }
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }
        public static List<T> ExecuteReaderList(string exec, params object[] parameters)
        {
            using (var dbContext = new KoeingEntities())
            {
                using (var conn = new SqlConnection(GetSMSConnection1()))
                {
                    using (var command = new SqlCommand(exec, conn))
                    {
                        conn.Open();
                        if(parameters!=null)
                        {
                            command.Parameters.AddRange(parameters);
                        }                        
                        command.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                
                                List<T> data = reader.MapToList<T>();
                                return data;
                            }
                        }
                        catch (Exception ex)
                        {

                            var err = ex;

                            //throw;
                            return null;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }
        public static List<T> RMSExecuteReaderList(string exec, params object[] parameters)
        {
            using (var dbContext = new KoeingEntities())
            {
                using (var conn = new SqlConnection(GetSMSConnection1()))
                {
                    using (var command = new SqlCommand(exec, conn))
                    {
                        conn.Open();
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        command.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            using (var reader = command.ExecuteReader())
                            {

                                List<T> data = reader.MapToList<T>();
                                return data;
                            }
                        }
                        catch (Exception ex)
                        {

                            var err = ex;

                            throw;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }
        public static List<T> ExecuteDataadapterList(string exec, params object[] parameters)
        {
            using (var dbContext = new KoeingEntities())
            {
                using (var conn = new SqlConnection(dbContext.Database.Connection.ConnectionString))
                {
                    using (var command = new SqlCommand(exec, conn))
                    {
                        conn.Open();
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        command.CommandType = CommandType.StoredProcedure;
                        try
                        {

                            using (var da = new SqlDataAdapter(command))
                            {
                                DataTable table = new DataTable();                               
                                da.Fill(table);
                                List<T> data = ConvertDataTable<T>(table);
                                return data;
                            }
                            //using (var reader = command.ExecuteReader())
                            //{

                            //    List<T> data = reader.MapToList<T>();
                            //    return data;
                            //}
                        }
                        catch (Exception ex)
                        {

                            var err = ex;

                            throw;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
            }
        }
        private static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                    {
                        if (dr[column.ColumnName] != DBNull.Value)
                        {
                            pro.SetValue(obj, dr[column.ColumnName], null);
                        }
                    }
                    else
                        continue;
                }
            }
            return obj;
        }

    }
    public static class DataReaderExtensions
    {
        /// <Summary>
        /// Map data from DataReader to list of objects
        /// </Summary>
        /// <typeparam name="T">Object</typeparam>
        /// <param name="dr">Data Reader</param>
        /// <returns>List of objects having data from data reader</returns>
        public static List<T> MapToList<T>(this DbDataReader dr) where T : new()
        {
            List<T> RetVal = null;
            var Entity = typeof(T);
            var PropDict = new Dictionary<string, PropertyInfo>();
            try
            {
                if (dr != null && dr.HasRows)
                {
                    RetVal = new List<T>();
                    var Props = Entity.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                    PropDict = Props.ToDictionary(p => p.Name.ToUpper(), p => p);
                    while (dr.Read())
                    {
                        T newObject = new T();
                        for (int Index = 0; Index < dr.FieldCount; Index++)
                        {
                            if (PropDict.ContainsKey(dr.GetName(Index).ToUpper()))
                            {
                                var Info = PropDict[dr.GetName(Index).ToUpper()];
                                if ((Info != null) && Info.CanWrite)
                                {
                                    var Val = dr.GetValue(Index);
                                    try
                                    {
                                        Info.SetValue(newObject, (Val == DBNull.Value) ? null : Val, null);
                                    }
                                    catch (Exception)
                                    {


                                    }
                                }
                            }
                        }
                        RetVal.Add(newObject);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return RetVal;
        }
        /// <Summary>
        /// Map data from DataReader to an object
        /// </Summary>
        /// <typeparam name="T">Object</typeparam>
        /// <param name="dr">Data Reader</param>
        /// <returns>Object having data from Data Reader</returns>
        public static T MapToSingle<T>(this DbDataReader dr) where T : new()
        {
            T RetVal = new T();
            var Entity = typeof(T);
            var PropDict = new Dictionary<string, PropertyInfo>();
            try
            {
                if (dr != null && dr.HasRows)
                {
                    var Props = Entity.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                    PropDict = Props.ToDictionary(p => p.Name.ToUpper(), p => p);
                    dr.Read();
                    for (int Index = 0; Index < dr.FieldCount; Index++)
                    {
                        if (PropDict.ContainsKey(dr.GetName(Index).ToUpper()))
                        {
                            var Info = PropDict[dr.GetName(Index).ToUpper()];
                            if ((Info != null) && Info.CanWrite)
                            {
                                var Val = dr.GetValue(Index);
                                Info.SetValue(RetVal, (Val == DBNull.Value) ? null : Val, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return RetVal;
        }
       
    }
}