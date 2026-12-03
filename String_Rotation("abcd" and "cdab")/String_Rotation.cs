namespace String_Rotation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str1 = "abcd";
            string str2 = "cdab";

            int offset = 0;
            int n = str1.Length;

            //Bonus Traditional Approach ---> Time: O(n^2) | Space: O(1)
            for (offset = 0; offset < n; offset++)
            {
                bool isStrignRotation = true;
                for (int i=0; i < str1.Length; i++ )
                {
                    if (str1[(offset + i)%n] != str2[i])
                    {
                        isStrignRotation = false;
                        break;
                    }
                }
                if (isStrignRotation)
                {
                    Console.WriteLine("it is rotated string");
                }
            }

            //Traditional Approach (Concatenation Trick — Optimal) --> Time: O(n^2) | Space: O(1)
            if (str1.Length != str2.Length)
            {
                Console.WriteLine("Above are not a Rotationed String");
            }
            else
            {
                string addOfBoth = str1 + str1;
                if (addOfBoth.Contains(str2))
                {
                    Console.WriteLine("Above are Rotationed String");
                }
                else
                {
                    Console.WriteLine("Above are not a Rotationed String");
                }
            }
            //
            //===============================================================

            bool isRotatedLinq = str1.Length == str2.Length &&
                                  (str1.Length == 0 || Enumerable.Range(0, str1.Length)
                                      .Any(i => (str1.Substring(i) + str1.Substring(0, i)) == str2));

   //     Inputs: str1 = "abcd"(Length = 4),  str2 = "cdab"(Length = 4)
   //       │
   //       ▼  str1.Length == str2.Length                ──► Guard 1: Must have same length
   //          4 == 4(True) ──► Continue
   //       │
   //       ▼  str1.Length == 0 || ...                   ──► Guard 2: Empty string check
   //          4 == 0(False) ──► Move to right side of '||'
   //       │
   //       ▼  Enumerable.Range(0, str1.Length)          ──► Generate all split indices(0 to 3)
   //          Indices: 0, 1, 2, 3
   //       │
   //       ▼  .Any(i => Substring(i) + Substring(0, i) == str2)  ──► Slice, swap & check each rotation
   //           i = 0: "abcd" + "" = "abcd" == "cdab" ? False
   //           i = 1: "bcd" + "a" = "bcda" == "cdab" ? False
   //           i = 2: "cd" + "ab" = "cdab" == "cdab" ? TRUE ──► STOP IMMEDIATELY!
   //           i = 3: (Skipped because.Any() already found a match)
   //       │
   //       ▼  Final Result: true

            Console.WriteLine("LINQ Result: " + isRotatedLinq);
            Console.ReadLine();

            //Time: O(n^2) | Space: O(n)
        }
    }
}
