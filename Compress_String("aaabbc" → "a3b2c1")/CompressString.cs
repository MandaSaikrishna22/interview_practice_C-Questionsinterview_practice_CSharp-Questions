using Microsoft.VisualBasic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Compress_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "aaabbc"; //a3b2c1

            StringBuilder sb = new StringBuilder();
            int count = 1;

            //loop need to start from 1 so that we dont get null exception. since we are comparing previous(i-1)
            for(int i =1; i < input.Length; i++)
            {
                if (input[i] == input[i - 1])
                {
                    count++;
                }
                else
                {
                    sb.Append(input[i-1]);
                    sb.Append(count);
                    count = 1;
                }
            }

            // Append the final character group after the loop finishes
            sb.Append(input[input.Length - 1]);
            sb.Append(count);

            Console.WriteLine(sb);

            //Time: O(n) | Space: O(n)

            //=================================================================================


            string compressedLINQ = string.Concat(
                Enumerable.Range(0, input.Length)
                          .Where(i => i == 0 || input[i] != input[i - 1])
                          .Select(i => input[i].ToString() + input.Skip(i).TakeWhile(c => c == input[i]).Count())
            );
   //     Input: "aaabbc"(Index map: 0:'a', 1:'a', 2:'a', 3:'b', 4:'b', 5:'c')
   //       │
   //       ▼  Enumerable.Range(0, input.Length)                ──► Generate all indices(0 to 5)
   //           Indices: 0, 1, 2, 3, 4, 5
   //       │
   //       ▼  .Where(i => i == 0 || input[i] != input[i - 1])  ──► Keep ONLY indices where a new run starts
   //           i = 0('a')->First index(i == 0)    ──► KEEP 0
   //           i = 1('a')->Same as index 0('a')   ──► skip
   //           i = 2('a')->Same as index 1('a')   ──► skip
   //           i = 3('b')->Different from 2('a')  ──► KEEP 3
   //           i = 4('b')->Same as index 3('b')   ──► skip
   //           i = 5('c')->Different from 4('b')  ──► KEEP 5
   //           Starting indices left: { 0, 3, 5 }
   //       │
   //       ▼  .Select(i => input[i] + Skip(i).TakeWhile(...))  ──► Jump to each start index & count run
   //           i = 0: 'a' + "aaabbc".TakeWhile('a')  ──► "a" + 3 = "a3"
   //           i = 3: 'b' + "bbc".TakeWhile('b')     ──► "b" + 2 = "b2"
   //           i = 5: 'c' + "c".TakeWhile('c')       ──► "c" + 1 = "c1"
   //           Sequence produced: { "a3", "b2", "c1" }
   //       │
   //       ▼  string.Concat(...)                               ──► Join all strings into one
   //           Result: "a3b2c1"

            Console.WriteLine(compressedLINQ);

            Console.ReadLine();
            
        }
    }
}
