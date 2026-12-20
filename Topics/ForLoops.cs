namespace ForLoops 
{
    public static class ForLoop 
    {
        public static void Run()
        {
            Console.WriteLine("----------------");


            for (int i = 0; i< 5; i++)
            {
                Console.WriteLine("Hi");
            }

            for (int i = 0; i <= 10; i += 2)
            {
                Console.WriteLine(i);
            }


            Console.WriteLine("What do you want to repeat? : ");
            string message = Console.ReadLine();
            Console.WriteLine("How many times do you want to repeat it? ");
            int loopCounter = Convert.ToInt32(Console.ReadLine());

            if(loopCounter <= 0)
            {
                Console.WriteLine("Sorry, enter number above 0");
            }
            else
            {
                for( int i = 0; i < loopCounter; i++)
                {
                    Console.WriteLine(message);
                }
            }

           
        }
    }
}