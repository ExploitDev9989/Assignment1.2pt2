using System;

namespace Assignment1._2pt2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("In Assignment1.2 pt2 we will be fining the sum of the first 10 numbers.");

            int sum = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.Write(i + " ");
                sum += i;
            }

            Console.WriteLine();
            Console.WriteLine("The sum of the first 10 natural numbers are : " + sum);


        }
    }
}
