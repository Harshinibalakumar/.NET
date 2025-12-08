using System;

class SalesTrendAnalysis
{
    static void Main()
    {
        Console.Write("Enter number of days in the month: ");
        int n = int.Parse(Console.ReadLine());

        int[] sales = new int[n];

        Console.WriteLine("\nEnter sales for each day:");
        for (int i = 0; i < n; i++)
        {
            Console.Write("Day " + (i + 1) + ": ");
            sales[i] = int.Parse(Console.ReadLine());
        }

       
        Console.WriteLine("\nOriginal Sales Data:");
        foreach (int s in sales) Console.Write(s + " ");

        int[] sortedSales = (int[])sales.Clone();
        Array.Sort(sortedSales);

        Console.WriteLine("\n\nSorted Sales Data:");
        foreach (int s in sortedSales) Console.Write(s + " ");

        
        int total = 0;
        int highest = sales[0];
        int lowest = sales[0];

        foreach (int s in sales)
        {
            total += s;
            if (s > highest) highest = s;
            if (s < lowest) lowest = s;
        }

        Console.WriteLine($"\n\nTotal Sales: {total}");
        Console.WriteLine($"Highest Sales: {highest}");
        Console.WriteLine($"Lowest Sales: {lowest}");

        Console.Write("\nEnter a sales number to search: ");
        int key = int.Parse(Console.ReadLine());

        bool found = false;
        foreach (int s in sales)
        {
            if (s == key)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine($"{key} exists in the data.");
        else
            Console.WriteLine($"{key} does NOT exist in the data.");

        int[] backupSales = (int[])sales.Clone();
        Console.WriteLine("\nBackup copy created.");

        
        Console.WriteLine("\nEnter another set of sales data to compare:");
        int[] sales2 = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write("Day " + (i + 1) + ": ");
            sales2[i] = int.Parse(Console.ReadLine());
        }

        bool equal = true;
        for (int i = 0; i < n; i++)
        {
            if (sales[i] != sales2[i])
            {
                equal = false;
                break;
            }
        }

        if (equal)
            Console.WriteLine("Both sales sets are EQUAL.");
        else
            Console.WriteLine("Both sales sets are NOT equal.");
    }
}
