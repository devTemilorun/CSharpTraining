namespace SwitchStatement
{
    public static class SwitchStatements
    {
        public static void Run()
        {

            Console.Write("Enter a day of the week: ");
            int day = Convert.ToInt32(Console.ReadLine());


            switch (day)
            {
                case 1: Console.WriteLine("Mon");
                    break;
                case 2: Console.WriteLine("Tues");
                    break;
                case 3: Console.WriteLine("Wed");
                    break;
                case 4: Console.WriteLine("Thur");
                    break;
                case 5: Console.WriteLine("Fri");
                    break;
                case 6: Console.WriteLine("Sat");
                    break;
                case 7: Console.WriteLine("Sun");
                    break;
                default: Console.WriteLine("Invalid Number, Enter value between 1 and 7");
                    break;
            }



            Console.WriteLine("----------------");
        }
    }
}