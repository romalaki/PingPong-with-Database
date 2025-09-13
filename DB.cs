using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace itproger
{
    internal class DB
    {
        private MySqlConnection _conn = new MySqlConnection("server=localhost;port=3306;user=root;password=root;database=itproger;");

        public void OpenConn() { if (_conn.State == System.Data.ConnectionState.Closed)_conn.Open(); }
        public void CloseConn() { if (_conn.State == System.Data.ConnectionState.Open) _conn.Close(); }
        public MySqlConnection GetConnection() {  return _conn; }
    }
}
