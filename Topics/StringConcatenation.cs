namespace StringConcatenation
{
    public static class StringConcatenations
    {
        public static void Run()
        {
            Console.WriteLine("---------String Concatenation---------");

             string name = "Aba";
            int age = 23;

            Console.WriteLine("Your name is " + name + " and your age is " + age);
            Console.WriteLine($"Your name is {name} and your age is {age}" ); 
            Console.WriteLine("Your name is {0} and your age is {1}", name , age ); 


            Console.WriteLine(string.Concat("Your name is ", name, " and your age is ", age));
        }
    }
}