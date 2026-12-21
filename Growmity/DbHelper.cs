using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Growmity
{
    // Centralizes connection creation and common SQL execution patterns.
    internal class DbHelper
    {
        // Update the server name here if the local SQL Server instance changes.
        private static readonly string ConnectionString =
            @"Data Source=LAPTOP-9JV30ET0\SQLEXPRESS;Initial Catalog=GrowmityDB;Integrated Security=True;";

        // Creates a new connection using the configured database connection string.
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Executes a row-returning query and returns its results in a DataTable.
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Bind parameters so values are supplied separately from the SQL text.
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                // Execute the query and load all returned rows into memory.
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        // Executes an insert, update, or delete statement and returns the affected row count.
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Bind any supplied parameters before running the statement.
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                // Open the connection, then run the non-query command.
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Executes a single-value query and returns its first column from the first row.
        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Bind any supplied parameters before running the query.
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                // Open the connection, then return the query's single result value.
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
