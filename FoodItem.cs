using System;

namespace FoodBankInventorySystem
{
    public class FoodItem
    {
        public string Name { get; }
        public string Category { get; }
        public int Quantity { get; private set; }
        public DateTime ExpirationDate { get; }

        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.");
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category cannot be empty.");
            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            Name = name.Trim();
            Category = category.Trim();
            Quantity = quantity;
            ExpirationDate = expirationDate.Date;
        }

        public override string ToString()
        {
            return $"{Name} | {Category} | Qty: {Quantity} | Expires: {ExpirationDate:yyyy-MM-dd}";
        }
    }
}