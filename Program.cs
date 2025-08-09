using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monthly_Sales_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int monthsInYear = 12;
            float[] sales = new float[monthsInYear];
            string[] monthNames = {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

            Console.WriteLine("=== Monthly Sales Entry ===");

            // Input sales for each month
            for (int i = 0; i < monthsInYear; i++)
            {
                while (true)
                {
                    Console.Write($"Enter sales for {monthNames[i]}: ");
                    bool isValid = float.TryParse(Console.ReadLine(), out sales[i]);

                    if (!isValid || sales[i] < 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a non-negative number.");
                    }
                    else
                    {
                        break;
                    }
                }
            }

            // Initialize variables for tracking
            float highestSale = sales[0];
            float lowestSale = sales[0];
            int highestMonthIndex = 0;
            int lowestMonthIndex = 0;
            float totalSales = 0;

            // Process sales data
            for (int i = 0; i < monthsInYear; i++)
            {
                totalSales += sales[i];

                if (sales[i] > highestSale)
                {
                    highestSale = sales[i];
                    highestMonthIndex = i;
                }

                if (sales[i] < lowestSale)
                {
                    lowestSale = sales[i];
                    lowestMonthIndex = i;
                }
            }

            float averageSales = totalSales / monthsInYear;

            // Display results
            Console.WriteLine("\n=== Sales Summary ===");
            Console.WriteLine($"Highest Sales: {highestSale} in {monthNames[highestMonthIndex]}");
            Console.WriteLine($"Lowest Sales: {lowestSale} in {monthNames[lowestMonthIndex]}");
            Console.WriteLine($"Average Monthly Sales: {averageSales:F2}");
        }
    }
}
