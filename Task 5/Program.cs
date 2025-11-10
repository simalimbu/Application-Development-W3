using System;

public class Program
{
    public static void Main(string[] args)
    {
        // --- Task 1: Sum from 1 to N using for loop ---
        Console.Write("Enter a number N: ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }
        Console.WriteLine("Sum from 1 to " + N + " is: " + sum);


        // --- Task 2: Print numbers 1 to 20 using while loop ---
        Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");
        int num = 1;
        while (num <= 20)
        {
            if (num % 4 == 0)
            {
                num++;
                continue; // Skip multiples of 4
            }

            if (num == 15)
            {
                break; // Stop when number is 15
            }

            Console.WriteLine(num);
            num++;
        }


        // --- Task 3: Sum of all elements in an array using foreach loop ---
        Console.WriteLine("\nEnter size of array: ");
        int size = Convert.ToInt32(Console.ReadLine());
        int[] numbers = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write("Enter element " + (i + 1) + ": ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        int total = 0;
        foreach (int value in numbers)
        {
            total += value;
        }

        Console.WriteLine("Sum of all elements in array: " + total);
    }
}
