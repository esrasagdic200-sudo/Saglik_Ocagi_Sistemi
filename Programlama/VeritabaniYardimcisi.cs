using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Data;


namespace Programlama
{
    public class VeritabaniYardimcisi
    {

        public static string yol = "Data Source=sohats.db;Version=3;";
        public static DataTable Sorgu(string sql)
        {
            using (var conn = new SQLiteConnection(yol))
            {
                conn.Open();
                var da = new SQLiteDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
