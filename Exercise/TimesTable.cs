namespace TimesTable
{
    public static class TimesTables
    {

        // Ask the user for a number for the table 
        // write a for loop to print X times table 
        public static void Run()
        {
            Console.WriteLine("------Times table");

            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine("{0} X {1} = {2} ", i, number, i * number);
            }
        }
    }
}