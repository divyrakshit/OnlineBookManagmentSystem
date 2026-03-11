using System;
using Microsoft.Data.SqlClient;

public class Program {
    public static void Main() {
        var connStr = "Server=localhost\\SQLEXPRESS;Database=OnlineBookstoreDb;Trusted_Connection=True;TrustServerCertificate=True";
        using var conn = new SqlConnection(connStr);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Id, Username, Email, PasswordHash FROM Users", conn);
        using var reader = cmd.ExecuteReader();
        while(reader.Read()) {
            Console.WriteLine("ID: " + reader["Id"] + " | User: " + reader["Username"] + " | Email: " + reader["Email"] + " | HashLength: " + reader["PasswordHash"].ToString().Length);
            Console.WriteLine("Hash: " + reader["PasswordHash"]);
            Console.WriteLine("---");
        }
    }
}
