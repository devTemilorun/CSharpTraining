namespace VerbatimStringLiteral
{
    public static class VerbatimStringLiterals
    {
        public static void Run()
        {
            Console.WriteLine("------ Verbatim String Literals ( @ )");

            /*      /t = tab     \n = new line          \" = to escape "     \\ = \         */


            string path = "C:\\Users\\CoffeeNCode\\Desktop\\C# Course";
            Console.WriteLine(path); 

            path = @"C:\Users\CoffeeNCode\Desktop\C# Course";
            Console.WriteLine(path);

            string name = @"Hello ""someone"" ";
            Console.WriteLine(name);


            name = "Hello 'someone' ";
            Console.WriteLine(name);

        }
    }
}    