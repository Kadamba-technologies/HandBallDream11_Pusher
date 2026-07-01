using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandBallDream11_Pusher
{

    public class MasterDAL
    {
        #region Properties
        SqlConnection con;
        SqlDataAdapter Ada;
        SqlCommand Sqlcmd;
        DataSet Dset;
        DataTable Dt;
        string RetrunStr;
        string connectionString;
        #endregion

        public MasterDAL(string connectionString)
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString);
            this.connectionString = connectionString;
        }

        private void GetConnection()
        {
            if (con.State == ConnectionState.Closed) con.Open();
        }
        /// <summary>
        /// Pass query to Execute
        /// </summary>
        /// <param name="Query">Query</param>
        /// <returns>Boolean</returns>
        public Boolean ExecuteQuery(String Query)
        {
            Boolean Result = false;
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                Sqlcmd.CommandTimeout = 0;
                Sqlcmd.ExecuteNonQuery();
                Result = true;
            }
            catch (Exception ex)
            {
                con.Close();
                return Result;
            }
            finally
            {
                con.Close();
            }
            return Result;
        }
        /// <summary>
        /// Pass query to get DataTable
        /// </summary>
        /// <param name="Query">Query</param>
        /// <returns>DataTable</returns>
        public DataTable GetDataTable(string Query)
        {
            Dt = new DataTable();
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                Ada = new SqlDataAdapter(Sqlcmd);
                Ada.Fill(Dt);
            }
            catch (Exception ex)
            {
                con.Close();
                return Dt;
            }
            finally
            {
                con.Close();
            }
            return Dt;
        }
        /// <summary>
        /// Pass query to get DataSet
        /// </summary>
        /// <param name="Query">Query</param>
        /// <returns>DataSet</returns>
        public DataSet GetDataSet(string Query)
        {
            Dset = new DataSet();
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                Sqlcmd.CommandTimeout = 500;
                Ada = new SqlDataAdapter(Sqlcmd);
                Ada.Fill(Dset);
            }
            catch (Exception ex)
            {
                con.Close();
                return Dset;
            }
            finally
            {
                con.Close();
            }
            return Dset;
        }
        /// <summary>
        /// Pass query to get String
        /// </summary>
        /// <param name="Query">Query</param>
        /// <returns>string</returns>
        public String GetSingleValue(string Query)
        {
            RetrunStr = string.Empty;
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                Sqlcmd.CommandTimeout = 0;
                RetrunStr = Sqlcmd.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                con.Close();
                return RetrunStr;
            }
            finally
            {
                con.Close();
            }
            return RetrunStr;
        }


        public String GetSingleValue1(string Query)
        {
            RetrunStr = string.Empty;
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                Sqlcmd.CommandTimeout = 0;
                RetrunStr = Sqlcmd.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {

                con.Close();
                return RetrunStr;
            }
            finally
            {
                con.Close();
            }
            return RetrunStr;
        }
        /// <summary>
        /// Pass query to get DateTime
        /// </summary>
        /// <param name="Query">Query</param>
        /// <returns>DateTime</returns>
        public DateTime GetDateTime(string Query)
        {
            DateTime DateTimeVal = DateTime.Now;
            try
            {
                GetConnection();
                Sqlcmd = new SqlCommand(Query, con);
                DateTimeVal = Convert.ToDateTime(Sqlcmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                con.Close();
                return DateTimeVal;
            }
            finally
            {
                con.Close();
            }
            return DateTimeVal;
        }
        /// <summary>
        /// Pass SP name and hash table to get Dataset
        /// </summary>
        /// <param name="SpName">SpName</param>
        /// <param name="parameterstable">HashTable of parameters</param>
        /// <returns>DataSet</returns>
        public DataSet GetDatasetFromSP(string SpName, Hashtable parameterstable)
        {
            {
                try
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    Sqlcmd = new SqlCommand(SpName, con);
                    Ada = new SqlDataAdapter(Sqlcmd);
                    Sqlcmd.CommandTimeout = 500;
                    Sqlcmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter spType;
                    foreach (DictionaryEntry de in parameterstable)
                    {
                        spType = Sqlcmd.Parameters.AddWithValue(de.Key.ToString(), de.Value == "" ? DBNull.Value : de.Value);
                    }
                    Ada.Fill(Dset);
                    con.Close();
                    return Dset;
                }
                catch (Exception ex)
                {
                    con.Close();
                }
                return Dset;
            }
        }




    }
    public static class MyExtensions
    {
        public static List<Dictionary<string, object>> ToJson(this System.Data.DataTable dt)
        {
            List<Dictionary<string, object>> parentRow;
            Dictionary<string, object> childRow;
            parentRow = new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName, row[col]);
                }
                parentRow.Add(childRow);
            }

            return parentRow;
        }
        public static List<Dictionary<string, object>>[] ToJson(this System.Data.DataSet ds)
        {
            List<Dictionary<string, object>>[] parentRow1 = new List<Dictionary<string, object>>[ds.Tables.Count];
            foreach (DataTable dt in ds.Tables)
            {

                List<Dictionary<string, object>> parentRow;
                Dictionary<string, object> childRow;
                parentRow = new List<Dictionary<string, object>>();


                foreach (DataRow row in dt.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        childRow.Add(col.ColumnName, row[col]);
                    }
                    parentRow.Add(childRow);
                }
                parentRow1[ds.Tables.IndexOf(dt)] = new List<Dictionary<string, object>>();
                parentRow1[ds.Tables.IndexOf(dt)] = parentRow;
            }

            return parentRow1;
        }
    }
}
