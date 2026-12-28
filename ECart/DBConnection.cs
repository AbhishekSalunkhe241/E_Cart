using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;

namespace ECart
{
    public class DBConnection
    {
        public static OracleConnection GetConnection()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            OracleConnection con = new OracleConnection(connectionString);

            return con;
        }
    }
}