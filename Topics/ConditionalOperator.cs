namespace ConditionalOperator
{
    public static class ConditionalOperators
    {
        public static void Run()
        {
            Console.WriteLine("------ConditionalOperator----- '?'");

            int age = -10;
            // condition ? true : false
            string result = age >= 0 ? "Valid" : "Invalid";
            Console.WriteLine(result);

        }
    }
}