using System.Diagnostics;

namespace FactorialUsingIterationAndRecursive
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 5;

            int result = 1;

            // 1. Iterative Approach -> Time: O(n) | Space: O(1)
            for (int i = 1; i <= number; i++)
            {
                result= result * i;
            }
            Console.WriteLine("Factorial of Result is "+result);


            //==============================================================================

            // 2. Recursive Approach -> Time: O(n) | Space: O(n)
            int recursiveResult =FactorialRecursive(number);

            Console.WriteLine("Factorial of Recursive Result is "+recursiveResult);


            //=================================================================================

            long factorialLINQ = number < 0
                                ? throw new ArgumentOutOfRangeException(nameof(number))
                                : Enumerable.Range(1, number).Aggregate(1L, (acc, x) => acc * x);
   //     Input: number = 5
   //       │
   //       ▼  number < 0 ?  ──► False(5 >= 0, proceed)
   //       │
   //       ▼  Enumerable.Range(1, 5)  ──► Generates sequence: { 1, 2, 3, 4, 5 }
   //       │
   //       ▼  .Aggregate(1L, (acc, x) => acc * x)

            Console.WriteLine("Factorial of LINQ Result is " + factorialLINQ);

        }
        static int FactorialRecursive(int n)
        {
            if (n <= 1)
            {
                return n;
            }
            else
            {
                return n*FactorialRecursive(n-1);
            }
        }
    }
}
