using System;

class DiagonalDifference
{
    static void Main()
    {
        Console.Write("Enter size of square matrix (n): ");
        int n = int.Parse(Console.ReadLine());

        int[,] mat = new int[n, n];

        Console.WriteLine("\nEnter matrix elements:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"Element [{i},{j}]: ");
                mat[i, j] = int.Parse(Console.ReadLine());
            }
        }

        int primarySum = 0;
        int secondarySum = 0;

        for (int i = 0; i < n; i++)
        {
            primarySum += mat[i, i]; 
            secondarySum += mat[i, n - 1 - i]; 
        }

        int difference = Math.Abs(primarySum - secondarySum);

        Console.WriteLine($"\nPrimary Diagonal Sum = {primarySum}");
        Console.WriteLine($"Secondary Diagonal Sum = {secondarySum}");
        Console.WriteLine($"Absolute Difference = {difference}");
    }
}
