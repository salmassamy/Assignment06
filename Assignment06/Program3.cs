using System;

namespace Assignment06
{
    class Program3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Project 3: E-commerce Discounts");

            Console.Write("Enter user type (Regular / Premium / Guest): ");
            string type = Console.ReadLine();

            User user;
            if (type.Equals("Regular", StringComparison.OrdinalIgnoreCase))
                user = new RegularUser();
            else if (type.Equals("Premium", StringComparison.OrdinalIgnoreCase))
                user = new PremiumUser();
            else
                user = new GuestUser();

            Console.Write("Enter Product Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            Discount discount = user.GetDiscount();
            decimal discountAmount = discount != null ? discount.CalculateDiscount(price, qty) : 0;
            decimal finalPrice = (price * qty) - discountAmount;

            Console.WriteLine($"Discount Applied: {discount?.Name ?? "No Discount"}");
            Console.WriteLine($"Discount Amount: {discountAmount:C}");
            Console.WriteLine($"Final Price: {finalPrice:C}");
        }
    }
}
