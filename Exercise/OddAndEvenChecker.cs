namespace OddAndEvenChecker
{
    public static class OddAndEvenCheckers
    {

        //  Create & initialize 2 ints
        //  Make a variablr to work out the remainder
        //  Output remainder to the screen
        //  Change the first int variable to another number 
        //     and recalculate the remainder
        //     output new remainder to the screen 
        public static void Run()
        {
            Console.WriteLine("----------------");

            int num1 = 10;
            int num2 = 2;
            int remainder = num1 % num2;

            Console.WriteLine(remainder);


            num1 = 11;
            remainder = num1 % num2;            
            Console.WriteLine(remainder);



        }
    }
}