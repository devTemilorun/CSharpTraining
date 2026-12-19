namespace IfStatement
{
    public static class IfStatements
    {
        public static void Run()
        {
            Console.WriteLine("----------------");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Your name is "+ name + " and your age is " + age);

            Console.WriteLine();

            if(age < 0 || age > 150)
            {
                Console.WriteLine("Invalid Age Input");
            }
            else
            {
                if(age >= 18 && age <= 25) // == > >= < <= != || &&
                {
                    Console.WriteLine("Your are between 18 and 25");
                }
                else if (age >= 26)
                {
                    Console.WriteLine("Your are 26 or Older");
                }
            }
            if (age <= 17)
            {
                Console.WriteLine("Your are Younger");
            }
            
            Console.WriteLine();


            Console.Write("Enter the first number: ");
            int numberA = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the Second number: ");
            int numberB = Convert.ToInt32(Console.ReadLine());

            int answer = numberA * numberB;

            Console.Write("Value of " + numberA + " x " + numberB + ": ");
            int actualAnswer = Convert.ToInt32(Console.ReadLine());

            if (answer == actualAnswer)
            {
                Console.WriteLine("Well done!");
            }
            else
            {
                Console.WriteLine("Close but it was wrong");
            }

        }
    }
}