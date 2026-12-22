namespace StringIsNullOrEmpty
{
    public static class StringIsNullOrEmptys
    {
        public static void Run()
        {
            Console.WriteLine(" ----------- String Is Null Or Emptys Function-----");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine($"Your name is {name}");

            if (!string.IsNullOrEmpty(name))
            {
                Console.WriteLine("it not empty");
                Console.WriteLine($"Your name is {name}");
                
                
            }
                
        }
    }
}