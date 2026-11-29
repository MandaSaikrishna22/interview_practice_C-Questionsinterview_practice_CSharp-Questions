namespace String_Palndrome_or_not
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string palindrome = "radar";
            palindrome.ToLower();//to make it case sensitive
            bool palFlag = true;

            //using two-pointer approach.
            int left = 0;
            int right = palindrome.Length - 1;
            while (left < right)
            {
                if(palindrome[left] != palindrome[right])
                {
                    palFlag = false;
                    break;
                }
                left++;
                right--;
            }
            if (palFlag)
            {
                Console.WriteLine(palindrome+" it is a palindrome");
            }
            else
            {
                Console.WriteLine(palindrome + " it is not a palindrome");
            }
            Console.ReadLine();

            //Traditional Approach (Two-Pointer — Optimal) : Time: O(n) | Space: O(1)
            //=========================================================================

            // [OR] //

            //=========================================================================

            //using LINQ
            string palindromeLINQ = palindrome.ToLower();
            string reversed = new string(palindromeLINQ.Reverse().ToArray());

            //LINQ Approach : Time: O(n) | Space: O(n)

            //=========================================================================
        }
    }
}
