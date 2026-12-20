using System.Globalization;

namespace NumericFormatting
{
    public static class NumericFormattings
    {
        public static void Run()
        {
            Console.WriteLine("------Numeric Operation-----");

            double value = 1000D / 12.34D;

            Console.WriteLine(value);
            Console.WriteLine(string.Format("{0:0.0}" , value));
            Console.WriteLine(string.Format("{0:0.#}" , value));
            Console.WriteLine(string.Format("{0:0.00}" , value));
            Console.WriteLine(string.Format("{0:0.000}" , value));
            Console.WriteLine(string.Format("{0:0.0000}" , value));


            double money = -10D / 3D;
            Console.WriteLine(string.Format("${0:0.00}" , money));
            Console.WriteLine(money.ToString("C"));
            Console.WriteLine(money.ToString("C0"));
            Console.WriteLine(money.ToString("C1"));
            Console.WriteLine(money.ToString("C2"));

            Console.WriteLine(money.ToString("C", CultureInfo.CurrentCulture));
            Console.WriteLine(money.ToString("C", CultureInfo.CreateSpecificCulture("en-GB")));
            Console.WriteLine(money.ToString("C", CultureInfo.CreateSpecificCulture("en-US")));
            Console.WriteLine(money.ToString("C", CultureInfo.CreateSpecificCulture("en-AU")));
        }
    }
}