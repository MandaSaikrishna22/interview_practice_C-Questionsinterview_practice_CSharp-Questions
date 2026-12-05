using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SwapTwoNumbersWithOut_ThirdVariable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 25;

            Console.WriteLine("Before Swap :" +"a is :" + a +" b is :" + b);

            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine("After Swap :" + "a is :" + a + " b is :" + b);

            //1. Arithmetic Approach (+ and -) --> Time: O(1) | Space: O(1)

            //=============================================================================================

            int a2 = 10;
            int b2 = 25;

            Console.WriteLine($"Before Swap: a2 = {a2}, b2 = {b2}"); // a2 = 10, b2 = 25

            a2 = a2 ^ b2;
            b2 = a2 ^ b2;
            a2 = a2 ^ b2;

            //            1.How Bitwise XOR(^) Makes Swapping Possible
            //              The ^ operator compares two integers bit by bit. For each bit position, it outputs 1 if the bits are different, and 0 if they are the same:

            //             0 ^ 0 = 0
            //             1 ^ 1 = 0
            //             0 ^ 1 = 1
            //             1 ^ 0 = 1

//            Bit Value -->  128,64,32,16,8,4,2,1 --> Total
//                   10 -->    0, 0, 0, 0,1,0,1,0 --> 8 + 2 = 10
//                   25 -->    0, 0, 0, 1,1,0,0,1 --> 16 + 8 + 1 = 25


            Console.WriteLine($"Before Swap: a2 = {a2}, b2 = {b2}");// a2 = 25, b2 = 10

            //2. Bitwise XOR Approach (^ — Overflow-Safe) --> Time: O(1) | Space: O(1)

            //============================================================================================

            int a3 = 10;
            int b3 = 25;

            (a3, b3) = (b3, a3);

            Console.WriteLine($"After Swap: a3 = {a3}, b3 = {b3}"); // a3 = 25, b3 = 10

            //3. Modern C# Tuple Deconstruction ((a, b) = (b, a))

            //What Tuple Deconstruction Does Under the Hood: Although(a, b) = (b, a) avoids declaring a third variable in C# source code, the Roslyn
            //compiler still emits a hidden temporary local variable in Intermediate Language (IL) to evaluate the right-hand side safely before
            //assignment.
        }
    }
}
