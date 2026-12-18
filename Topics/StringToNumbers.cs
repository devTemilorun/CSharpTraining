namespace StringToNumbers
{
    public static class StringToNumber
    {
        public static void Run()
        {
            string textAge = "-23";
            int age = Convert.ToInt32(textAge); 

            string textBigNumber = "-900000000";
            long bigNumber = Convert.ToInt64(textBigNumber);

            string textPrice = "-55.2";
            double price = Convert.ToDouble(textPrice);

            string textPrecision = "5.000001";
            float precision = Convert.ToSingle(textPrecision);

            string textMoney = "14.99";
            decimal money = Convert.ToDecimal(textMoney);



            Console.WriteLine("----------------");
            Console.WriteLine(age);
            Console.WriteLine(bigNumber);
            Console.WriteLine(price);
            Console.WriteLine(precision);
            Console.WriteLine(money);
        }
    }
}