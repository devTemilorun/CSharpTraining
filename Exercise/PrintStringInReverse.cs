namespace PrintStringInReverse
{
    public static class PrintStringInReverses

            // Ask user to input message
            // Print in Order
            // Print in reverse
    {
        public static void Run()
        {
            Console.Write("Enter your message: ");
            string message = Console.ReadLine();

            for (int i = 0; i < message.Length; i++)
            {
                Console.Write(message[i]);
            }

            Console.WriteLine();

            for(int i = message.Length - 1; i >= 0; i--)
            {
                Console.Write(message[i]);
            }

            
        }
    }
}