namespace CountVowelsAndConsonants
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Hello, World! 123";
            // Output:
            // Vowels: 3
            // Consonants: 7

            int vowels = 0;
            int consonants = 0;

            foreach(char c in text.ToLower())
            {
                if (char.IsLetter(c))// Ignore spaces, digits, and special symbols
                {
                    if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    {
                        vowels++;
                    }
                    else
                    {
                        consonants++;
                    }
                }
            }
            Console.WriteLine("Vowels :" +vowels);
            Console.WriteLine("Consonants :"+consonants);

            // Traditional Approach(Single - Pass Loop — Optimal) --> Time: O(n) | Space: O(1)

            //=================================================================================================

            string vowelChars = "aeiouAEIOU";

            int vowelsLINQ = text.Count(c => vowelChars.Contains(c));
            int consonantsLINQ = text.Count(c => char.IsLetter(c) && !vowelChars.Contains(c));

            Console.WriteLine($"Vowels: {vowelsLINQ}");         // Output: 3
            Console.WriteLine($"Consonants: {consonantsLINQ}"); // Output: 7

            Console.ReadLine();

            // LINQ Approach(Count with char.IsLetter) --> Time: O(n) | Space: O(1)
        }
    }
}
