namespace WhileLoops
{
    public static class WhileLoop
    {
        public static void Run()
        {
           
            Console.WriteLine("-------- while Loops");

             int i = 0;

            while (i < 10)
            {
                i++;
                Console.WriteLine(i);
            }


            Console.Write("enter the first number: ");
            int numberA = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter the second number: ");
            int numberB = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            int answer = numberA * numberB;
            int actualAnswer = 0;

            Console.Write("Whats the Value of " + numberA + " x " + numberB + "?  ");
            Console.WriteLine();

            // while (answer != actualAnswer)
            // {
            //     actualAnswer = Convert.ToInt32(Console.ReadLine());

            //     if (answer != actualAnswer)
            //     {
            //         Console.WriteLine("Close but it was wrong");
            //         Console.WriteLine();
            //     }
               
            // }
            do
            {
                actualAnswer = Convert.ToInt32(Console.ReadLine());

                if (answer != actualAnswer)
                {
                    Console.WriteLine("Close but it was wrong");
                    Console.WriteLine();
                }
            } while (answer != actualAnswer);


            Console.WriteLine("well done!");

            

            Console.ReadLine();
        }
    }
}