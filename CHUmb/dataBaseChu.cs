using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace CHUmb
{
    internal class DataBaseChu
    {
        public MySqlConnection connection;
        public DataBaseChu()
        {
            string connectionString = "server=localhost;user=root;password=;database=chumb";
            this.connection = new MySqlConnection(connectionString);
        }
    }
}
