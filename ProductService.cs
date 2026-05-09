using System;

namespace InventorySystem
{
    public class ProductService
    {
        private Repository<Product> repository = new Repository<Product>();
        private int currentId = 1;

        public void AddProduct(string name, double price, int quantity)
        {
            if (price < 0 || quantity < 0)
            {
                Console.WriteLine("Price and Quantity cannot be negative!");
                return;
            }

            Product product = new Product
            {
                Id = currentId++,
                Name = name,
                Price = price,
                Quantity = quantity
            };

            repository.Add(product);

            Console.WriteLine("Product added successfully!");
        }

        public void ShowAllProducts()
        {
            var products = repository.GetAll();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        }

        public Product FindProductById(int id)
        {
            return repository.Find(p => p.Id == id);
        }

        public void RemoveProduct(int id)
        {
            Product product = FindProductById(id);

            if (product != null)
            {
                repository.Remove(product);
                Console.WriteLine("Product removed.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void UpdatePrice(int id, double newPrice)
        {
            Product product = FindProductById(id);

            if (product != null)
            {
                product.Price = newPrice;
                Console.WriteLine("Price updated.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void FindByName(string name)
        {
            var products = repository.GetAll();

            foreach (var product in products)
            {
                if (product.Name.ToLower().Contains(name.ToLower()))
                {
                    Console.WriteLine(product);
                }
            }
        }
    }
}