using Microsoft.VisualBasic;
using System.Timers;

namespace Reverse_a_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Sai";

            //using reverse iteraion 
            char [] charsReverse = name.ToCharArray();

            for(int i= charsReverse.Length-1;i>=0;i--)
            {
                Console.Write(charsReverse[i]);
            }
            Console.ReadLine();
            //===========================================================================

            /// [or] ///

            //===========================================================================
            //using LINQ
            char[] reversedChars = name.Reverse().ToArray();
            foreach (char c in reversedChars)
            {
                Console.Write(c);
            }
            Console.ReadLine();
            //==========================================================================

            /// [or] ///

            //===========================================================================
            //using two-pointer approach
            int left = 0;int right = charsReverse.Length - 1;
            while (left < right)
            {
                char temp = charsReverse[right];
                charsReverse[right] = name[left];
                charsReverse[left] = temp;

                left++;
                right--;
            }
            foreach(char c in charsReverse)
            {
                Console.Write(c);
            }
            Console.ReadLine();

            //=============================================================================
            //Time & Space Complexity: Both approaches are $O(n)$ time and $O(n)$ space(because strings are 
            //    immutable in C#, a new character array/string must be allocated).

        }
    }
}
