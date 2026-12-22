namespace StringEqualsFunction
{
    public static class StringEqualsFunctions
    {
        public static void Run()
        {
            Console.WriteLine("-----------String Equals Function-----");

            string message = "Hello";
            string compare = "Hello";

            if (message.Equals(compare))
            {
                Console.WriteLine("same");
            }
            else
            {
                Console.WriteLine("Diff");
            }

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            if (!name.Equals(""))
            {
                Console.WriteLine($"Your name is {name}");
            }
            else
            {
                Console.WriteLine("invalid name input");
            } 


        }
    }
}