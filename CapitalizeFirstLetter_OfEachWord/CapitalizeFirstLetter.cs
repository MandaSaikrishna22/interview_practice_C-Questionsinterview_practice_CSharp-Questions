using System.Diagnostics;
using System.Reflection.Metadata;
using System.Timers;

namespace CapitalizeFirstLetter_OfEachWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sentence = "  hello   wORLd from c#  "; // Output:   Hello   World From C#

            string[] splittedSenetence=sentence.Split(' ');

            for(int i = 0; i < splittedSenetence.Length; i++)
            {
                if (splittedSenetence[i].Length > 0)
                {
                    char firstLetterCapitalize = char.ToUpper(splittedSenetence[i][0]);
                    string restOfWord = splittedSenetence[i].ToString().Substring(1).ToLower();

                    splittedSenetence[i] = firstLetterCapitalize + restOfWord;
                }
            }

            string result = string.Join(" ", splittedSenetence);

            Console.WriteLine(result);

            //Time : O(n) | Space : O(n)
            /*
        =========================================================================
        TIME & SPACE COMPLEXITY BREAKDOWN
        =========================================================================

        1. Why Time Complexity Is O(n) (Not O(n^2)):
           Even though there is a loop (or .Select()) over the words, each
           character in the original string of length 'n' is processed a constant
           number of times:

           - sentence.Split(' '):
             Scans all 'n' characters once to find space delimiters -> O(n).

           - Loop / .Select(...):
             char.ToUpper(word[0]) is O(1), and word.Substring(1).ToLower()
             processes the remaining characters of each word once. Across all
             words combined, the total characters processed is at most 'n' -> O(n).

           - string.Join(" ", ...):
             Copies all capitalized words and spaces into one final string
             buffer -> O(n).

           Total Time = O(n) + O(n) + O(n) = O(n).

        2. Why Space Complexity Is O(n):
           - sentence.Split(' ') allocates a string[] array and individual word
             substrings totaling O(n) heap memory.
           - Creating each capitalized word (firstLetter + restOfWord) and the
             final joined string allocates another O(n) on the managed heap.

           Total Auxiliary Space = O(n).

        3. Key Interview Notes:
           - Skip .ToArray() before string.Join(): string.Join(string, IEnumerable<string>)
             accepts .Select(...) directly without allocating an extra array.
           - Single-character words (e.g., "a" or "I"): "a".Substring(1) safely
             returns "" in C# without throwing an ArgumentOutOfRangeException.
           - Lower GC Pressure Alternative: A single-pass char[] loop (or
             string.Create with Span<char>) also runs in O(n) time and O(n)
             space while avoiding intermediate per-word string allocations.
        =========================================================================
        */

            //==============================================================================================================

            string exactSpacingResultLINQ = string.Join(" ",
                sentence
                    .Split(' ')
                    .Select(word => word.Length > 0
                        ? char.ToUpper(word[0]) + word.Substring(1).ToLower()
                        : string.Empty));

            Console.WriteLine($"Exact Spacing: \"{exactSpacingResultLINQ}\"");
            // Output: Exact Spacing: "  Hello   World From C#  "

        }
    }
}
