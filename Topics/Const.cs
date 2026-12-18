namespace Const
{
    public static class Consts
    {
        public static void Run( )
        {
            Console.WriteLine("----------------");

            const int vat = 20;
            const double percentVAT = vat / 100D;

            int balance = 1000;

            Console.WriteLine(balance * percentVAT); 
        }
    }    
}