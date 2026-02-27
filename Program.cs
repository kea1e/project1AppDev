using System;
using System.Collections.Generic;

namespace Project1_Submission
{
    class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Item(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }

    class PurchasedItem
    {
        public Item Item { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }

        public PurchasedItem(Item item, int quantity)
        {
            Item = item;
            Quantity = quantity;
            Total = item.Price * quantity;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- Menu Catalog ---
            List<Item> catalog = new List<Item>
            {
                new Item(1, "Fruit Salad",  9.95m),
                new Item(2, "Pasta Salad", 12.00m),
                new Item(3, "Smoothie",     4.95m),
                new Item(4, "Fruit Juice",  3.95m),
                new Item(5, "Cupcake",      3.00m),
                new Item(6, "Shortcake",    6.00m)
            };

            List<PurchasedItem> cart = new List<PurchasedItem>();

            // --- Welcome Banner ---
            Console.WriteLine("============================================");
            Console.WriteLine("       Welcome to the Meal Order System     ");
            Console.WriteLine("============================================");
            Console.WriteLine();

            // --- Display Menu ---
            Console.WriteLine("Our Menu:");
            Console.WriteLine("--------------------------------------------");
            foreach (Item item in catalog)
            {
                Console.WriteLine($"  {item.Id}. {item.Name,-15} ${item.Price,6:F2}");
            }
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine();

            // --- Collect Quantities ---
            Console.WriteLine("Please enter the quantity for each item (0 to skip):");
            Console.WriteLine();

            foreach (Item item in catalog)
            {
                int quantity = -1;

                while (true)
                {
                    Console.Write($"  Quantity for {item.Name}: ");
                    string input = Console.ReadLine() ?? string.Empty;

                    if (!int.TryParse(input, out quantity))
                    {
                        Console.WriteLine("  Invalid input. Please enter a whole number.");
                        continue;
                    }

                    if (quantity < 0)
                    {
                        Console.WriteLine("  Quantity cannot be negative. Please try again.");
                        continue;
                    }

                    break;
                }

                if (quantity > 0)
                {
                    cart.Add(new PurchasedItem(item, quantity));
                }
            }

            // --- Receipt ---
            Console.WriteLine();
            Console.WriteLine("============================================");
            Console.WriteLine("                  RECEIPT                  ");
            Console.WriteLine("============================================");

            if (cart.Count == 0)
            {
                Console.WriteLine("  No items purchased.");
            }
            else
            {
                decimal subtotal = 0m;

                Console.WriteLine($"  {"Item",-18} {"Qty",4}  {"Price",7}  {"Total",8}");
                Console.WriteLine("  " + new string('-', 42));

                foreach (PurchasedItem purchased in cart)
                {
                    Console.WriteLine(
                        $"  {purchased.Item.Name,-18} {purchased.Quantity,4}" +
                        $"  ${purchased.Item.Price,6:F2}  ${purchased.Total,7:F2}"
                    );
                    subtotal += purchased.Total;
                }

                decimal taxRate   = 0.095m;
                decimal taxAmount = subtotal * taxRate;
                decimal grandTotal = subtotal + taxAmount;

                Console.WriteLine("  " + new string('-', 42));
                Console.WriteLine($"  {"Subtotal:",-28} ${subtotal,7:F2}");
                Console.WriteLine($"  {"Tax (9.5%):",-28} ${taxAmount,7:F2}");
                Console.WriteLine("  " + new string('=', 42));
                Console.WriteLine($"  {"Grand Total:",-28} ${grandTotal,7:F2}");
            }

            Console.WriteLine("============================================");
            Console.WriteLine();
            Console.WriteLine("  Thank you for your purchase!");
            Console.WriteLine();
            Console.Write("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
