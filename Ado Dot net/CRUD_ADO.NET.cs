using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=MSI;Database=CRUD;Trusted_Connection=True;Encrypt=False;";

        Console.WriteLine("Choose Operation:");
        Console.WriteLine("1. Insert Customer");
        Console.WriteLine("2. Get Customer by ID");
        Console.WriteLine("3. Get All Customers");
        Console.WriteLine("4. Get Total Customer Count (ExecuteScalar)");

        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                InsertCustomer(connectionString);
                break;

            case 2:
                GetCustomerById(connectionString);
                break;

            case 3:
                GetAllCustomers(connectionString);
                break;

            case 4:
                GetCustomerCount(connectionString);  // <-- ExecuteScalar example
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }

    // ---------------- INSERT ----------------
    static void InsertCustomer(string connectionString)
    {
        Console.WriteLine("Enter Name:");
        string name = Console.ReadLine();

        Console.WriteLine("Enter Email:");
        string email = Console.ReadLine();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();

            string query = "INSERT INTO Customers (Name, Email) VALUES (@Name, @Email)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);

                int rowsAffected = cmd.ExecuteNonQuery();

                Console.WriteLine(rowsAffected > 0
                    ? "Record inserted successfully!"
                    : "Insert failed.");
            }
        }
    }

    // ---------------- SELECT BY ID ----------------
    static void GetCustomerById(string connectionString)
    {
        Console.WriteLine("Enter Customer ID:");
        int id = Convert.ToInt32(Console.ReadLine());

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();

            string query = "SELECT Id, Name, Email FROM Customers WHERE Id = @Id";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine("ID: " + reader["Id"]);
                        Console.WriteLine("Name: " + reader["Name"]);
                        Console.WriteLine("Email: " + reader["Email"]);
                    }
                    else
                    {
                        Console.WriteLine("No record found for ID: " + id);
                    }
                }
            }
        }
    }

    // ---------------- SELECT ALL ----------------
    static void GetAllCustomers(string connectionString)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();

            string query = "SELECT Id, Name, Email FROM Customers";

            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine("----- All Customers -----");

                while (reader.Read())
                {
                    Console.WriteLine("ID: " + reader["Id"]);
                    Console.WriteLine("Name: " + reader["Name"]);
                    Console.WriteLine("Email: " + reader["Email"]);
                }
            }
        }
    }

    // ---------------- EXECUTE SCALAR EXAMPLE ----------------
    static void GetCustomerCount(string connectionString)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();

            // ExecuteScalar returns a single value (first column of first row)
            string query = "SELECT COUNT(*) FROM Customers";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                // ExecuteScalar returns object -> we convert it to int
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                Console.WriteLine($"Total number of customers: {count}");
            }
        }
    }
}
