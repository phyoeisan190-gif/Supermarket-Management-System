using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarketManagement
{
    class DatabaseConnection
    {
        private MySql.Data.MySqlClient.MySqlConnection connection;

        public DatabaseConnection()
        {
            string connectionString = "Server=127.0.0.1;Database=marketdb;Uid=root;Pwd=root;";
            connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
        }

        public MySql.Data.MySqlClient.MySqlConnection GetConnection()
        {
            return connection;
        }
    }
}
