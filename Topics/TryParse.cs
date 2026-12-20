namespace TryParse
{
    public static class TryParses
    {
        public static void Run()
        {
            Console.WriteLine("------ TryParse -----");

            bool success = true;

            while (success)
            {
                Console.Write("Enter a Number:  ");
                string numInput = Console.ReadLine();


                if (int.TryParse(numInput, out int num))
                {
                    success = false;
                    Console.WriteLine(num);
                }
                else
                {
                    Console.WriteLine("Failed to convert");
                }
            }

            

           
        }
    }
}