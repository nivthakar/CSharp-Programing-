
using System;

class dollar
{
    static void Main()
    {
        double dollar, rupees;
        int choice;

        double rate = 90;

        Console.WriteLine("===== CURRENCY CONVERTER =====");
        Console.WriteLine("1. Dollar to Indian Rupees");
        Console.WriteLine("2. Display Exchange Rate");

        Console.Write("\nEnter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            Console.Write("\nEnter Amount in Dollars ($): ");
            dollar = Convert.ToDouble(Console.ReadLine());

            if (dollar > 0)
            {
                switch (choice)
                {
                    case 1:
                        rupees = dollar * rate;

                        Console.WriteLine("\nDollar Amount = $" + dollar);
                        Console.WriteLine("Exchange Rate = Rs. " + rate);
                        Console.WriteLine("Indian Rupees = Rs. " + rupees);
                        break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Please Enter Valid Amount!");
            }
        }
        else if (choice == 2)
        {
            Console.WriteLine("1 Dollar = Rs. " + rate);
        }
        else
        {
            Console.WriteLine("Invalid Choice!");
        }

        Console.ReadLine();
    }
}
