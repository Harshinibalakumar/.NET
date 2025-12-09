using System;

class SnakePattern
{
    static void Main()
    {
        int[,] mat = {
            {10, 20, 30, 40},
            {50, 60, 70, 80},
            {27, 29, 37, 48},
            {32, 33, 39, 50}
        };

        int n = mat.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            if (i % 2 == 0) // left to right
            {
                for (int j = 0; j < n; j++)
                    Console.Write(mat[j, i] + " ");
            }
            else // right to left
            {
                for (int j = n - 1; j >= 0; j--)
                    Console.Write(mat[j, i] + " ");
            }
        }
    }
}

