using System;

class StudentMarksReport
{
    static void Main()
    {
        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());

        int[] marks = new int[n];

       
        Console.WriteLine("\nEnter marks of students:");
        for (int i = 0; i < n; i++)
        {
            Console.Write("Student " + (i + 1) + ": ");
            marks[i] = int.Parse(Console.ReadLine());
        }

        
        Console.WriteLine("\nOriginal Marks:");
        foreach (int m in marks) Console.Write(m + " ");

        
        int[] sortedMarks = (int[])marks.Clone();
        Array.Sort(sortedMarks);

        Console.WriteLine("\n\nSorted Marks:");
        foreach (int m in sortedMarks) Console.Write(m + " ");

        
        int total = 0;
        int highest = marks[0];
        int lowest = marks[0];

        foreach (int m in marks)
        {
            total += m;
            if (m > highest) highest = m;
            if (m < lowest) lowest = m;
        }

        Console.WriteLine($"\n\nTotal Marks: {total}");
        Console.WriteLine($"Highest Mark: {highest}");
        Console.WriteLine($"Lowest Mark: {lowest}");

        
        Console.Write("\nEnter a mark to search: ");
        int key = int.Parse(Console.ReadLine());

        bool found = false;
        foreach (int m in marks)
        {
            if (m == key)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine($"{key} is present in the marks list.");
        else
            Console.WriteLine($"{key} is NOT present in the marks list.");

      
        int[] backupMarks = (int[])marks.Clone();
        Console.WriteLine("\nBackup copy of marks created.");

       
        Console.WriteLine("\nEnter another set of marks to compare:");
        int[] marks2 = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Student " + (i + 1) + ": ");
            marks2[i] = int.Parse(Console.ReadLine());
        }

        bool identical = true;
        for (int i = 0; i < n; i++)
        {
            if (marks[i] != marks2[i])
            {
                identical = false;
                break;
            }
        }

        Console.WriteLine(identical
            ? "\nBoth sets of marks are IDENTICAL."
            : "\nBoth sets of marks are NOT identical.");
    }
}

