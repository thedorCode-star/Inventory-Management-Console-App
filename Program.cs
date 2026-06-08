using System;

namespace InventoryManagementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "📦 Inventory Management App";
            InventoryManager manager = new InventoryManager();

            // Loop: Main menu
            bool running = true;
            while (running)
            {
                DisplayMainMenu();
                string choice = Console.ReadLine();

                // Switch: Main menu options
                switch (choice)
                {
                    case "1":
                        AddProductFlow(manager);
                        break;
                    case "2":
                        manager.ViewAllProducts();
                        break;
                    case "3":
                        UpdateProductFlow(manager);
                        break;
                    case "4":
                        RestockProductFlow(manager);
                        break;
                    case "5":
                        RemoveProductFlow(manager);
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("\n👋 Thank you for using the Inventory Management App!");
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please enter a number from 1 to 6.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Method: Display main menu
        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine("📦 Inventory Management System 📦".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine("1. Add New Product");
            Console.WriteLine("2. View All Products");
            Console.WriteLine("3. Update Product Details");
            Console.WriteLine("4. Restock Product");
            Console.WriteLine("5. Remove Product");
            Console.WriteLine("6. Exit");
            Console.Write("\nEnter your choice (1-6): ");
        }

        // Method: Add product flow calling manager method
        static void AddProductFlow(InventoryManager manager)
        {
            Console.Clear();
            Console.WriteLine("📥 Add New Product 📥".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));

            Console.Write("Enter product name: ");
            string name = Console.ReadLine();

            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price < 0)
            {
                Console.Write("Enter product price: R");
                if (decimal.TryParse(Console.ReadLine(), out price) && price >= 0)
                    break;
                Console.WriteLine("❌ Invalid price. Please enter a non-negative number.");
            }

            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
            {
                Console.Write("Enter product quantity: ");
                if (int.TryParse(Console.ReadLine(), out quantity) && quantity >= 0)
                    break;
                Console.WriteLine("❌ Invalid quantity. Please enter a non-negative integer.");
            }

            manager.AddProduct(name, price, quantity);
            Console.WriteLine("✅ Product added successfully!");
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }

        // Method for selling products
        static void UpdateProductFlow(InventoryManager manager)
        {
            if(!manager.HasProducts())
            {
                Console.WriteLine("📭 No products available to update.");
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.WriteLine("✏️ Sell Product ✏️".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));
            manager.ViewAllProductsAlternative();
            Console.Write("\nEnter the ID of the product to sell: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.Write("Enter the ID of the product to sell: ");
                if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                    break;
                Console.WriteLine("❌ Invalid ID. Please enter a positive integer.");
            }
            Console.Write("Enter the quantity to sell: ");
            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
            {
                Console.Write("Enter the quantity to sell: ");
                if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0)
                    break;
                Console.WriteLine("❌ Invalid quantity. Please enter a positive integer.");
            }
            manager.SellProduct(id, quantity);
            Console.WriteLine("\n✅ Product sold successfully!");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
            

        }

        // Method for restocking products
        static void RestockProductFlow(InventoryManager manager)
        {
            if(!manager.HasProducts())
            {
                Console.WriteLine("📭 No products available to restock.");
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.WriteLine("🔄 Restock Product 🔄".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));
            manager.ViewAllProductsAlternative();
            Console.Write("\nEnter the ID of the product to restock: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.Write("Enter the ID of the product to restock: ");
                if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                    break;
                Console.WriteLine("❌ Invalid ID. Please enter a positive integer.");
            }
            Console.Write("Enter the quantity to restock: ");
            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
            {
                Console.Write("Enter the quantity to restock: ");
                if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0)
                    break;
                Console.WriteLine("❌ Invalid quantity. Please enter a positive integer.");
            }
            manager.RestockProduct(id, quantity);
            Console.WriteLine("\n✅ Product restocked successfully!");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();  
        }

        // Method for removing products
        static void RemoveProductFlow(InventoryManager manager)
        {
            if(!manager.HasProducts())
            {
                Console.WriteLine("📭 No products available to remove.");
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.WriteLine("🗑️ Remove Product 🗑️".PadLeft(60, ' '));
            Console.WriteLine("=".PadLeft(60, '='));
            manager.ViewAllProductsAlternative();
            Console.Write("\nEnter the ID of the product to remove: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.Write("Enter the ID of the product to remove: ");
                if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                    break;
                Console.WriteLine("❌ Invalid ID. Please enter a positive integer.");
            }
            manager.RemoveProduct(id);
            Console.WriteLine("\n✅ Product removed successfully!");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }
    }
}
