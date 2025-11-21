using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DB
{
    internal class Program
    {
        static DataAccess d = new DataAccess();
        static public string connection= "Data Source=srv2\\pupils;Initial Catalog=WebAPI_216339176;Integrated Security=True;";
        static public void insertCategories() { 
            bool flag=true;
            int count = 0;
            
            while (flag)
            {
                count+=d.insertCategory(connection);
                Console.WriteLine("Category inserted successfully!");
                Console.WriteLine("Do you want to continue inserting? Y/N");
                char s = char.Parse(Console.ReadLine());
                if(s=='N' || s=='n')
                    flag=false;
            }
            Console.WriteLine($"{count} rows affected!");
        }
        static public void insertProducts()
        {
            bool flag = true;
            int count = 0;
            DataAccess d = new DataAccess();
            while (flag)
            {
                count = d.insertProduct(connection);
                Console.WriteLine("Do you want to continue inserting? Y/N");
                char s = char.Parse(Console.ReadLine());
                Console.WriteLine("Product inserted successfully!");
                if (s == 'N' || s == 'n')
                    flag = false;              
            }
            Console.WriteLine($"{count} rows affected!");
        }
        static void Main(string[] args)
        {
            insertCategories();
            insertProducts();
            d.PrintTable("Categories",connection);
            Console.WriteLine("---------------------------------");
            d.PrintTable("Products", connection);
        }
    }
}
