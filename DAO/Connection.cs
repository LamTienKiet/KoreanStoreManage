using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using System.Configuration;

namespace KoreaStore.DAO
{
    internal class Connection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = "Server=LAPTOP-F2OLT55O\\SQLEXPRESS;Database=KoreanStore;Trusted_Connection=True;TrustServerCertificate=True;";
            return new SqlConnection(connectionString);
        }
    } 
}
