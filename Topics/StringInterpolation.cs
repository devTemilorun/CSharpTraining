namespace StringInterpolation
{
    public static class StringInterpolations
    {
        public static void Run()
        {
            Console.WriteLine("----- String Interpolation---------" ); 


            string name = "Aba";
            int age = 23;

            Console.WriteLine("Your name is " + name + " your age is " + age);
            Console.WriteLine($"Your name is {name} your age is {age}" ); 
        }
    }
}