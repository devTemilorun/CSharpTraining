namespace EmptyString
{
    public static class EmptyStrings
    {
        public static void Run()
        {
            Console.WriteLine("-----------Empty String---------");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            if(name != string.Empty)
            {
                Console.WriteLine($"Your name is {name}");
            }
            else
            {
                Console.WriteLine("Name is Empty");
            }
        }
    }
}