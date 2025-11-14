using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Initialize array
        int[] numbers = { 3, 7, 12, 19, 21, 25, 30 };

        // Step 2: Ask user for input
        Console.Write("Enter a number to search for: ");
        int target = int.Parse(Console.ReadLine());

        bool found = false; // to track if number was found

        // Step 3: For loop to search through array
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == target)
            {
                Console.WriteLine($"Number found at position {i}!");
                found = true;
                break; // stop loop immediately
            }
        }

        // Step 4: After loop ends
        if (!found)
        {
            Console.WriteLine("Number not found in the list.");
        }
    }
}
