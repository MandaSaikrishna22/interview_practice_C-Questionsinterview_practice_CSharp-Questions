namespace FibonacciSeries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = 5; // Output: 0 1 1 2 3
            int first = 0;
            int second = 1;

            //Traditional Approach(Iterative Loop — Optimal)
            if (count <= 0)
            {
                Console.WriteLine(first);
            }
            else
            {
                for (int i = 0; i < count; i++) // Start at 0 so it runs 5 times
                {
                    Console.Write(first + " ");
                    int next = first + second;
                    first = second;
                    second = next;


                }
            }
            //Time: O(n) | Space: O(1)
            //==================================================================================

            List<long> fibonacciLINQ = Enumerable.Range(0, count)
                .Aggregate(new List<long>(), (list, index) =>
                {
                    if (index == 0)
                    {
                        list.Add(0);
                    }
                    else if (index == 1)
                    {
                        list.Add(1);
                    }
                    else
                    {
                        list.Add(list[index - 1] + list[index - 2]);
                    }

                    return list;
                });
            //Time: O(n) | Space: O(n)

            Console.WriteLine();
            Console.WriteLine(string.Join(" ", fibonacciLINQ));
            //=============================================================================

            int fibRecursive= FibonacciRecursive(count);

            for (int n =0;n < count;n++ )
            {
                Console.Write(FibonacciRecursive(n)+" ");
            }
            //Recursive Approach(Naive Recursion) -> Time: O(2^n) per call | Space: O(n) call stack
            Console.ReadLine();

        }
        public static int FibonacciRecursive(int n)
        {
            if(n <= 1)
            {
                return n;
            }
            else
            {
                return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
            }

        }
    }
}
