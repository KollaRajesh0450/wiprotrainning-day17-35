using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

class AdoDemo1creation
{
    static void Main(string[] args)
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=wiprojuly2025;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        // using (SqlConnection connection = new SqlConnection(connectionString))
        // {

        //     connection.Open();
        //     Console.WriteLine("Connection opened successfully.");


        //     connection.Close();
        //     Console.WriteLine("Connection closed.");

        // }

        //select statement 

        // using (SqlConnection connection = new SqlConnection(connectionString))
        // {
        //      connection.Open();
        //     SqlCommand cmd = new SqlCommand("SELECT * FROM customer", connection);
        //     SqlDataReader reader = cmd.ExecuteReader(); 
        //     while (reader.Read())
        //      {
        //          Console.WriteLine($"ID: {reader["custid"]}, Name: {reader["name"]}, Salary: {reader["salary"]}");
        //      }

        //  }

        //inserting it in to the database 

        // using (SqlConnection connection = new SqlConnection(connectionString))
        // {
        //     connection.Open();


        //     SqlCommand cmd = new SqlCommand("insert into customer values(110,'durga', 20000)", connection);
        //     SqlDataReader reader = cmd.ExecuteReader();
        //     while (reader.Read())
        //     {
        //         Console.WriteLine($"ID: {reader["custid"]}, Name: {reader["name"]}, Salary: {reader["salary"]}");
        //     }

        //     Console.WriteLine("Record inserted successfully.");
        // }

        //dataset demo

        DataTable t1 = new DataTable("Student");
        t1.Columns.Add("sid", typeof(int));
        t1.Columns.Add("sname", typeof(string));
        t1.Columns.Add("city", typeof(string));
        t1.Rows.Add(101, "Ravi", "Hyderabad");
        t1.Rows.Add(102, "Sita", "Chennai");
        t1.Rows.Add(103, "Raju", "Bangalore");
        t1.Rows.Add(104, "Anu", "Delhi");
        t1.Rows.Add(105, "Kiran", "Mumbai");


        DataTable t2 = new DataTable("orders");
        t2.Columns.Add("orderid", typeof(int));
        t2.Columns.Add("sid", typeof(int));
        t2.Columns.Add("orderdate", typeof(DateTime));
        t2.Rows.Add(1, 101, DateTime.Now);
        t2.Rows.Add(2, 102, DateTime.Now.AddDays(-1));
        t2.Rows.Add(3, 103, DateTime.Now.AddDays(-2));
        t2.Rows.Add(4, 101, DateTime.Now.AddDays(-3));
        t2.Rows.Add(5, 102, DateTime.Now.AddDays(-4));

        DataSet ds = new DataSet();
        ds.Tables.Add(t1);
        ds.Tables.Add(t2);

        foreach (DataTable t in ds.Tables)
        {
            Console.WriteLine($"--- Table: {t.TableName} ---");
            // Print column headers
            foreach (DataColumn column in t.Columns)
            {
                Console.Write($"{column.ColumnName}");
            }
            Console.WriteLine();
            foreach (DataRow row in t.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.WriteLine($"{item}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }           
    }
}

