using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

class program
{
    static void Main(string[] args)
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=wiprojuly2025;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("displayresc_cust", connection);
            cmd.CommandText = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", 1002);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Console.WriteLine($"ID: {reader["custid"]}, Name: {reader["name"]}, Salary: {reader["salary"]}");
            }
            else
            {
                Console.WriteLine("No Record found for the given custId.");
            }
        }
    }
}