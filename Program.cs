using System;
using System.Collections.Generic;

namespace FoodBankInventorySystem
{
    internal class Program
    {
        private static readonly List<FoodItem> Inventory = new();

        private static void Main(string[] args)
        {
            Console.Title = "Food Bank Inventory System";

            while (true)
            {
                PrintMenu();
                int choice = ReadIntInRange("Select an option (1-4): ", 1, 4);

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddFoodItem();
                        break;
                    case 2:
                        DeleteFoodItem();
                        break;
                    case 3:
                        PrintInventory();
                        break;
                    case 4:
                        Console.WriteLine("Goodbye.");
                        return;
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   Food Bank Inventory System");
            Console.WriteLine("====================================");
            Console.WriteLine("1) Add Food Item");
            Console.WriteLine("2) Delete Food Item");
            Console.WriteLine("3) Print Current Food Items");
            Console.WriteLine("4) Exit");
            Console.WriteLine("====================================");
        }

        private static void AddFoodItem()
        {
            Console.WriteLine("Add Food Item");
            Console.WriteLine("-------------");

            string name = ReadNonEmptyString("Name: ");
            string category = ReadNonEmptyString("Category: ");
            int quantity = ReadIntMin("Quantity (0 or more): ", 0);
            DateTime expiration = ReadDate("Expiration Date (YYYY-MM-DD): ");

            try
            {
                var item = new FoodItem(name, category, quantity, expiration);
                Inventory.Add(item);
                Console.WriteLine();
                Console.WriteLine("Item added:");
                Console.WriteLine(item);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error adding item: {ex.Message}");
            }
        }

        private static void DeleteFoodItem()
        {
            Console.WriteLine("Delete Food Item");
            Console.WriteLine("----------------");

            if (Inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty. Nothing to delete.");
                return;
            }

            PrintInventory(showHeader: false);

            int index = ReadIntInRange($"Enter the item number to delete (1-{Inventory.Count}): ", 1, Inventory.Count);
            FoodItem removed = Inventory[index - 1];
            Inventory.RemoveAt(index - 1);

            Console.WriteLine();
            Console.WriteLine("Removed:");
            Console.WriteLine(removed);
        }

        private static void PrintInventory(bool showHeader = true)
        {
            if (showHeader)
            {
                Console.WriteLine("Current Food Items");
                Console.WriteLine("------------------");
            }

            if (Inventory.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            // Optional: highlight expired items
            DateTime today = DateTime.Today;

            for (int i = 0; i < Inventory.Count; i++)
            {
                var item = Inventory[i];
                bool expired = item.ExpirationDate < today;

                Console.Write($"{i + 1}) {item}");
                if (expired) Console.Write("  <-- EXPIRED");
                Console.WriteLine();
            }
        }

        // ---------- Input Helpers ----------

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Please enter a non-empty value.");
            }
        }

        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Enter a valid whole number between {min} and {max}.");
            }
        }

        private static int ReadIntMin(string prompt, int min)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min)
                    return value;

                Console.WriteLine($"Enter a valid whole number greater than or equal to {min}.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime date))
                    return date.Date;

                Console.WriteLine("Enter a valid date in the format YYYY-MM-DD (example: 2026-02-15).");
            }
        }
    }
}
