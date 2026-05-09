using System;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            ProductService service = new ProductService();

            while (true)
            {
                Console.WriteLine("\n===== INVENTORY MENU =====");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Show All Products");
                Console.WriteLine("3. Find Product By Id");
                Console.WriteLine("4. Remove Product");
                Console.WriteLine("0. Exit");

                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter price: ");
                        double price = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Enter quantity: ");
                        int quantity = Convert.ToInt32(Console.ReadLine());

                        service.AddProduct(name, price, quantity);
                        break;

                    case "2":
                        service.ShowAllProducts();
                        break;

                    case "3":
                        Console.Write("Enter product Id: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Product found = service.FindProductById(id);

                        if (found != null)
                        {
                            Console.WriteLine(found);
                        }
                        else
                        {
                            Console.WriteLine("Product not found.");
                        }

                        break;

                    case "4":
                        Console.Write("Enter product Id to remove: ");
                        int removeId = Convert.ToInt32(Console.ReadLine());

                        service.RemoveProduct(removeId);
                        break;

                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
