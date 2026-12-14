namespace LcmAndHcf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1 = 48;
            int num2 = 18;

            int a = Math.Abs(num1);
            int b = Math.Abs(num2);


            //1. Division(Ladder) Method in C#, and the same loop calculates both LCM and HCF at once.

            int lcm = 1;
            int hcf = 1;


            int divisor = 2;

            // Keep dividing until both numbers are reduced to 1
            while (a > 1 || b > 1)
            {
                bool divisorA = a % divisor == 0;
                bool divisorB = b % divisor == 0;

                if(divisorA || divisorB)
                {
                    // Divisor divides at least one number -> include in LCM
                    lcm = lcm * divisor;

                    // Divisor divides BOTH numbers -> include in HCF
                    if (divisorA && divisorB)
                    {
                        hcf = hcf * divisor;
                    }

                    // Divide whichever number(s) are divisible; leave the other unchanged
                    if (divisorA)
                        a = a / divisor;
                    if(divisorB)
                        b = b / divisor; ;
                }
                else
                {
                    // Neither number is divisible -> move to the next divisor
                    divisor++;
                }
            }


            /*
            =====================================================================================================
            Step-by-Step Trace: Division (Ladder) Method for a = 48, b = 18
            Rule:
            - LCM: Multiply divisor whenever it divides AT LEAST ONE number (a or b).
            - HCF: Multiply divisor only when it divides BOTH numbers (a and b).

            | Step | Divisor | Current (a, b) | Divides Both?       | Next (a, b) | LCM          | HCF       |
            |------|---------|----------------|---------------------|-------------|--------------|-----------|
            | 1    | 2       | (48, 18)       | Yes                 | (24, 9)     | 1 × 2 = 2    | 1 × 2 = 2 |
            | 2    | 2       | (24, 9)        | No (24 only)        | (12, 9)     | 2 × 2 = 4    | 2         |
            | 3    | 2       | (12, 9)        | No (12 only)        | (6, 9)      | 4 × 2 = 8    | 2         |
            | 4    | 2       | (6, 9)         | No (6 only)         | (3, 9)      | 8 × 2 = 16   | 2         |
            | 5    | 2 → 3   | (3, 9)         | (2 divides neither) | (3, 9)      | 16           | 2         |
            | 6    | 3       | (3, 9)         | Yes                 | (1, 3)      | 16 × 3 = 48  | 2 × 3 = 6 |
            | 7    | 3       | (1, 3)         | No (3 only)         | (1, 1)      | 48 × 3 = 144 | 6         |

            Final Result: LCM = 144, HCF = 6
            Time Complexity: O(max(a, b)) | Space Complexity: O(1)
            =====================================================================================================
            */

            Console.WriteLine($"Numbers: {num1}, {num2}");
            Console.WriteLine($"LCM (Division Method): {lcm}"); // Output: 144
            Console.WriteLine($"HCF (Division Method): {hcf}"); // Output: 6

            //Time Complexity : O(\max(a, b)) in the worst case --> Because if a and b are large primes (e.g., 1,000,000,007), divisor++ loops over a billion numbers.
            //Space Complexity : O(1)


            //=======================================================================================================


            //2. LCM and HCF using Euclidean algorith 
            /*
             *                  |a|
             * LCM(a, b) = ------------- * |b|
             *               HCF(a, b)
             */

            

            int hCfEucld = FindHCF(num1, num2);
            int lcmEucld = FindLCM(num1, num2);


            Console.WriteLine($"Numbers: {num1} and {num2}");
            Console.WriteLine($"HCF (Euclidean): {hCfEucld}"); // Output: 6
            Console.WriteLine($"LCM (Formula):   {lcmEucld}"); // Output: 144

            // Time: O(log(min(a, b))) | Space: O(1)

            // ========================================================================================================

            // 3. HCF & LCM of an Array of Numbers (LINQ Aggregate)

            int[] numbers = { 12, 18, 24 };

            int arrayHcf = numbers.Aggregate(FindHCF);
            int arrayLcm = numbers.Aggregate(FindLCM);

            Console.WriteLine($"Array [{string.Join(", ", numbers)}] -> HCF: {arrayHcf}, LCM: {arrayLcm}");
            // Output: Array [12, 18, 24] -> HCF: 6, LCM: 72

            
            // Time: O(n * log(min)) | Space: O(1)
            // =====================================================================

            Console.ReadLine();

        }


        private static int FindHCF(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int remainder = a % b; ;
                a = b;
                b = remainder;
            }
            return a;
        }

        private static int FindLCM(int a, int b)
        {
            if (b == 0 || b == 0)
            {
                return 0;
            }

            int hcf = FindHCF(a, b);
            return (a / hcf) * b;
        }
    }
}
