using System;
namespace InventoryManagementApp
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"ID: {Id, -5} | Name: {Name, -20} | Price: R{Price, -8:F2} | Quantity: {Quantity, -5} units";
        }
    }
}