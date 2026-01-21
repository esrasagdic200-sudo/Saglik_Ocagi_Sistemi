using System.Data.SQLite;
using System.Data;

public static class Veritabanı
{
    private static string yol = "Data Source=sohats.db;Version=3;";

    public static DataTable SorguCalistir(string sql)
    {
        using (SQLiteConnection conn = new SQLiteConnection(yol))
        {
            conn.Open();
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    public static void KomutCalistir(string sql)
    {
        using (SQLiteConnection conn = new SQLiteConnection(yol))
        {
            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}