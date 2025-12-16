using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Ado_Dot_net
{
    class Program
    {
        static void check()
        {
            // 1️⃣ Your database connection string
            string connectionString = "Server=MSI;Database=CRUD;Trusted_Connection=True;Encrypt=False;";

            // 2️⃣ Create a SQL connection inside a 'using'
            //    'using' makes sure the connection closes automatically
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // 3️⃣ Create SqlDataAdapter with SELECT query
                //    It acts as a bridge between SQL Server and DataSet
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Id, Name FROM Employees", conn);

                // 4️⃣ Create an empty DataSet — like a container for tables
                DataSet ds = new DataSet();

                // 5️⃣ Fill the DataSet using adapter
                //    This does EVERYTHING internally:
                //    - Opens connection
                //    - Runs SELECT query
                //    - Creates DataTable inside DataSet
                //    - Loads all rows into that table
                //    - Closes connection automatically
                adapter.Fill(ds);

                // 6️⃣ Extract the first table from DataSet
                //    (Since our SELECT returns only one table)
                DataTable table = ds.Tables[0];

                // 7️⃣ Loop through each row inside the DataTable
                //    (Data is already in memory, no connection needed)
                foreach (DataRow row in table.Rows)
                {
                    // 8️⃣ Print values from Id and Name columns
                    Console.WriteLine(row["Id"] + " - " + row["Name"]);
                }
            }

            // 9️⃣ After exiting using block, connection is fully closed
            Console.WriteLine("Data fetched successfully.");
        }
    }

}
