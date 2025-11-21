using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB
{
    public class DataAccess
    {
        public int insertCategory(string connectionString)
        {
            Console.WriteLine("insert Category name:");
            string Category_name=Console.ReadLine();
            string query = "INSERT INTO Categories(Category_name)" +
                "VALUES(@Category_name)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Category_name", SqlDbType.VarChar).Value = Category_name;
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();
                return rowsAffected;
            }
        }

        public int insertProduct(string connectionString)
        {
            Console.WriteLine("insert category id:");
            int Category_id = int.Parse(Console.ReadLine());
            Console.WriteLine("insert product name:");
            string Product_name = Console.ReadLine();
            Console.WriteLine("insert product description:");
            string Product_description = Console.ReadLine();
            Console.WriteLine("insert product cost:");
            float Cost = float.Parse(Console.ReadLine());
            Console.WriteLine("insert image url:");
            string Image_url = Console.ReadLine();

            string query = "INSERT INTO Products(Category_id,Product_name,Product_description,Cost,Image_url)" +
                "VALUES(@Category_id,@Product_name,@Product_description,@Cost,@Image_url)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Category_id", SqlDbType.Int).Value = Category_id;
                cmd.Parameters.Add("@Product_name", SqlDbType.VarChar).Value = Product_name;
                cmd.Parameters.Add("@Product_description", SqlDbType.VarChar).Value = Product_description;
                cmd.Parameters.Add("@Cost", SqlDbType.Float).Value = Cost;
                cmd.Parameters.Add("@Image_url", SqlDbType.VarChar).Value = Image_url;
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();
                return rowsAffected;
            }
        }

        public void PrintTable(string table, string connectionString)
        {
            string qry = $"select * from {table}";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(qry, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        //Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                        //    reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write($"\t{reader[i]}");
                        }
                        Console.WriteLine();
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine (ex.Message);
                }
                Console.WriteLine ();
            }
        }

    }
}
