namespace ConsoleIO
{
    public static class ConsoleIOs
    {
        public static void Run()
        {
            Console.WriteLine("----------------");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            // Console.WriteLine(name);

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            // Console.WriteLine(age);

            Console.Write("Your name is "+ name + " and your age is " + age);
            
            
            Console.WriteLine();


        }
    }
}