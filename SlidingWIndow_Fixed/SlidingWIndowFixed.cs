using System.Security.AccessControl;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SlidingWindow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //sliding window is a way to look at a continous part of an arrray and move that part along without starting over each time

            int[] numbers = { 2, 1, 5, 1, 3, 2 };
            int windowSize = 3;

            int windowSum = 0;

            for(int i = 0; i < windowSize; i++)
            {
                windowSum = windowSum + numbers[i];
            }

            int maxSum = windowSum;

            for(int right = windowSize;right < numbers.Length; right++)
            {
                windowSum = windowSum + numbers[right];
                windowSum = windowSum - numbers[right - windowSize];

                maxSum = Math.Max(windowSum, maxSum);
            }

            //Traditional Approach(Optimal)Time: O(n) | Space: O(1)

            Console.WriteLine(maxSum); // Output: 9
            //==================================================================================


            int maxSumLINQ = Enumerable.Range(0, numbers.Length - windowSize + 1)
                                       .Select(i => numbers.Skip(i).Take(windowSize).Sum())
                                       .Max();

   //         numbers = { 2, 1, 5, 1, 3, 2 }   (Length = 6, windowSize = 3)
   //           │
   //           ▼  Enumerable.Range(0, 6 - 3 + 1)                     ──► Generates 4 starting indices: { 0, 1, 2, 3 }
   //           │
   //           ▼  .Select(i => numbers.Skip(i).Take(windowSize).Sum())
   //               i = 0 ──► [2, 1, 5] ──► 8
   //               i = 1 ──► [1, 5, 1] ──► 7
   //               i = 2 ──► [5, 1, 3] ──► 9
   //               i = 3 ──► [1, 3, 2] ──► 6
   //           │
   //           ▼  .Max()                                             ──► Returns 9numbers = { 2, 1, 5, 1, 3, 2 }   (Length = 6, windowSize = 3)
            
            //LINQ Approach -> Time: O(n * k) | Space: O(1)

            Console.WriteLine(maxSumLINQ); // Output: 9


        }
    }
}
