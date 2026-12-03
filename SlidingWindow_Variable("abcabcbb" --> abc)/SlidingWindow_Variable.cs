using System;
using System.Collections.Generic;

namespace SlidingWindow_Variable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "abcabcbb";
            int left = 0;
            int maxLength = 0;
            int longestStart = 0;

            var lastSeen = new Dictionary<char, int>();

            // Time: O(n) | Space: O(k) where k is unique characters
            for (int right = 0; right < text.Length; right++)
            {
                char current = text[right];

                // If character was seen inside the current window, jump left past its previous index
                if (lastSeen.ContainsKey(current))
                {
                    // Step 2: Read the old seat number from the sticky-note pad
                    int previousIndex = lastSeen[current];

                    // Step 3: Check if that old seat is still inside our rubber band
                    if (previousIndex >= left)
                    {
                        left = previousIndex + 1;
                    }
                }

                lastSeen[current] = right;

                int currentLength = right - left + 1;
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    longestStart = left;
                }
            }

            string longestSubstring = text.Substring(longestStart, maxLength);

            Console.WriteLine($"Max Length: {maxLength}");             // Output: 3
            Console.WriteLine($"Longest Substring: {longestSubstring}"); // Output: abc
            Console.ReadLine();


            #region Variable Sliding Window - Rubber Band Mental Model

            /*
             * Let's Play the Game With Just Our Eyes
             * ---------------------------------------
             * Imagine you are holding a rubber band around the letters.
             * - Your Left Hand holds the left side of the rubber band.
             * - Your Right Hand stretches the right side forward one letter at a time.
             * - Rule: No twin (duplicate) letters are allowed inside the rubber band.
             *
             * Watch what happens on: "a b c a b c b b"
             *
             * 1. Grab 'a' -> [ a ]
             *    - Any twins inside? No. Length = 1. (Best so far: 1)
             *
             * 2. Stretch Right Hand to 'b' -> [ a b ]
             *    - Any twins inside? No. Length = 2. (Best so far: 2)
             *
             * 3. Stretch Right Hand to 'c' -> [ a b c ]
             *    - Any twins inside? No. Length = 3. (Best so far: 3)
             *
             * 4. Stretch Right Hand to the next 'a' -> [ a b c a ]
             *    - BUZZER! You have two 'a's inside your rubber band! That breaks the rule.
             *    - How to fix it: Move your Left Hand forward to kick out the old 'a'.
             *    - Now your rubber band holds [ b c a ]. No twins! Length = 3.
             *
             * 5. Stretch Right Hand to 'b' -> [ b c a b ]
             *    - BUZZER! Two 'b's! Move your Left Hand forward to kick out the old 'b'.
             *    - Now you have [ c a b ]. Length = 3.
             *
             * 6. Stretch Right Hand to 'c' -> [ c a b c ]
             *    - BUZZER! Two 'c's! Kick out the old 'c'.
             *    - Now you have [ a b c ]. Length = 3.
             *
             * 7. Stretch Right Hand to 'b' -> [ a b c b ]
             *    - BUZZER! Two 'b's! Left Hand jumps past both 'a' and the old 'b'.
             *    - Now you have [ c b ]. Length = 2.
             *
             * 8. Stretch Right Hand to the last 'b' -> [ c b b ]
             *    - BUZZER! Two 'b's! Kick out 'c' and the old 'b'.
             *    - Now you have [ b ]. Length = 1.
             *
             * Game over! Looking back at the whole game, the biggest valid chunk
             * you ever held was 3 letters ("abc").
             *
             * Takeaway:
             * Right Hand stretches to add new letters;
             * Left Hand slides forward to drop old letters whenever a twin appears.
             */
        }
    }
}
