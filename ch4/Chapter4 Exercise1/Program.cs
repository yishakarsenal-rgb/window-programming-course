using System;

namespace Chapter4_Exercise1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Inside try block");
            }
            finally
            {
                Console.WriteLine("Inside finally block");
            }
            Console.ReadKey();
        }
    }
}