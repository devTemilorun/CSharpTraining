namespace StringIteration
{
    public static class StringIterations
    {
        public static void Run()
        {
            Console.WriteLine(" ----------- String Iteration-----");

            string message = "C# is awesome";
            // Console.WriteLine(message[0]); //c
            // Console.WriteLine(message[1]); // # 
            // Console.WriteLine(message[2]);// 
            // Console.WriteLine(message[3]);// i
            // Console.WriteLine(message[4]); //s

            for (int i = 0; i < message.Length; i++)
            {
                Console.Write(message[i]);
                Thread.Sleep(250);     // animation on the display ===== 1000ms = 1sec
            }

            Console.WriteLine();

            Console.WriteLine(message.Contains("C"));

            bool contains = false;

            for (int i = 0; i < message.Length; i++)
            {
                if (message[i].Equals('C'))
                {
                    contains = true;
                }
            }

            Console.WriteLine(contains);

            
        }
    }
}