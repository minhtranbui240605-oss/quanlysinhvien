using Microsoft.Data.SqlClient;

public class My_DB
{
    public SqlConnection conn = new SqlConnection(
        @"Data Source=.;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True");

    public void openConnection()
    {
        if (conn.State == System.Data.ConnectionState.Closed)
            conn.Open();
    }

    public void closeConnection()
    {
        if (conn.State == System.Data.ConnectionState.Open)
            conn.Close();
    }
}