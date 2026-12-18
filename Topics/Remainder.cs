namespace Remainder
{
    public static class Remainders
    {
        public static void Run()
        {
            Console.WriteLine("----------------");

            int firstNum = 10;
            int secondNum = 3;

            Console.WriteLine(firstNum % secondNum); //  it will only give us the remainder - 10/3 = 3r1
            Console.WriteLine(100 % 90);  // 100 / 90 = 1r10

        }
    }
}