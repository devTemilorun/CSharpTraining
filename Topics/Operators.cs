namespace Operators
{
    public static class Operator
    {
        public static void Run()
        {

            Console.WriteLine("----------------");

            int age = 23;

            age += 10; // addition
            Console.WriteLine(age);

            age -= 10; // substraction
            Console.WriteLine(age);

            age *=10; // multiplication
            Console.WriteLine(age);

            // for division, must change age to double first cuz you dont know what the outcome will be 



            age++; // samething as age +=1  
            Console.WriteLine(age);
            age--; // samething as age -=1  
            Console.WriteLine(age);


            string name = "Aba";
            name += " is programming";
            Console.WriteLine(name);     // samething as Console.WriteLine(name += " is Programming");


            char ch = 'a';
            ch += 'b';
            Console.WriteLine(ch);




            int i = 0;
            Console.WriteLine(++i);            
            Console.WriteLine(i++);  // this 2 is different 



            



        }
    }
}