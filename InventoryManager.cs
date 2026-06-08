using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementApp
{
    public class InventoryManager
    {
        // Control structure example: List initialization
        private List<Product> _products = new List<Product>();
        private int _nextId = 1;

        // ======= Create =======
        // Method definition example: Adding a new product
        public void AddProduct(string name, decimal price, int quantity)

        {
            // control structure example: if statement
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("❌ Error: Product name cannot be empty.");
                return;
            }
            if (price < 0)
            {
                Console.WriteLine("❌ Error: Price cannot be negative.");
                return;
            }
            if (quantity < 0) 
            {
                Console.WriteLine("❌ Error: Quantity cannot be negative.");
                return; 
            }

            // control structure example: object instantiation
            Product newProduct = new Product(_nextId, name, price, quantity);
            _products.Add(newProduct);
            _nextId++;

            Console.WriteLine($"✅ Product `{name}` added successfully with ID {newProduct.Id}");
        }

        // ======= Update - Sell Products =======
        public void SellProduct(int id, int quantity)
        {
            // control structure: if-else statement
            if (quantity <= 0)
            {
                Console.WriteLine("❌ Error: Quantity to sell must be greater than zero.");
                return;
            }

            Product product = FindProductById(id);
            if (product == null)
            {
                Console.WriteLine($"❌ Error: Product with ID {id} not found.");
                return;
            }

            if(product.Quantity >= quantity)
            {
                product.Quantity -= quantity;
                Console.WriteLine($"✅ Sold {quantity} units of `{product.Name}`. Remaining stock: {product.Quantity} units.");
            }
            else
            {
                Console.WriteLine($"❌ Error: Not enough stock to sell. Available quantity: {product.Quantity} units and requested: {quantity} units.");
            }
        }

        // ====== Update - Restock Products =======
        public void RestockProduct(int id, int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("❌ Error: Quantity to restock must be greater than zero.");
                return;
            }

            Product product = FindProductById(id);
            if (product == null)
            {
                Console.WriteLine($"❌ Error: Product with ID {id} not found.");
                return;
            }

            product.Quantity += quantity;
            Console.WriteLine($"✅ Restocked {quantity} units of `{product.Name}`. New stock: {product.Quantity} units.");
        }

        // ======= Read - View All Products =======
        public void ViewAllProducts()
        {
            Console.Clear();
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine("📦 Inventory Management System - Product List 📦".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));

            // Loop: for loop to display products
            if(_products.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
            }
            else
            {
                Console.WriteLine($"{"ID",-5} | {"Name",-20} | {"Price",-10} | {"Quantity",-10}");
                Console.WriteLine(new string('-', 60));

                for(int i = 0; i < _products.Count; i++)
                {
                    Product product = _products[i];
                    Console.WriteLine($"{product.Id,-5} | {product.Name,-20} | {product.Price,-10:C} | {product.Quantity,-10}");
                }
                Console.WriteLine("=".PadLeft(60, '='));
                Console.WriteLine($"📊 Total products in inventory: {_products.Count}");
            }
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();

        }

        // Alternative: View products using foreach loop
        public void ViewAllProductsAlternative()
        {
            if(_products.Count == 0)
            {
                Console.WriteLine("📭 No products in inventory.");
                return;    }
            else
            {
                Console.WriteLine($"{"ID",-5} | {"Name",-20} | {"Price",-10} | {"Quantity",-10}");
                Console.WriteLine(new string('-', 60));

                foreach(Product product in _products)
                {
                    Console.WriteLine($"{product.Id,-5} | {product.Name,-20} | {product.Price,-10:C} | {product.Quantity,-10}");
                }
                Console.WriteLine("=".PadLeft(60, '='));
                Console.WriteLine($"📊 Total products in inventory: {_products.Count}");
            }
        }

        // ======= Delete - Remove Product =======
        public void RemoveProduct(int id)
        {
            Product product = FindProductById(id);
            if (product == null)
            {
                Console.WriteLine($"❌ Error: Product with ID {id} not found.");
                return;
            }

            _products.Remove(product);
            Console.WriteLine($"✅ Product removed: `{product.Name}`");
        }

        // Helper method to find product by ID
        private Product FindProductById(int id)
        {
            // control structure: LINQ query
            return _products.FirstOrDefault(p => p.Id == id);
        }

        // Check if inventory has any products
        public bool HasProducts()
        {
            return _products.Count > 0;
        }
    }
}