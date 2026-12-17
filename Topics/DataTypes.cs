
namespace CTraining 
{
    public static class DataTypes
{
    public static void Run()
    {
        int age = 20; 
        long bigNumber = 900000000L;

        // int  is a number - int32 while long is a bigger number -int64     
        // ----- you can console.writeline(int.MaxValue or int.MinValue) / 
        // long.MaxValue or long.MinValue) to check each  min and max value

        // so we write int or long or double to tell c# what we mean 

        double price = 99.5D;

        float precision = 5.000001F;

        decimal money = 14.99M;


        Console.WriteLine(age);
        Console.WriteLine(bigNumber);

        Console.WriteLine(price);
        Console.WriteLine(precision);
        Console.WriteLine(money);


        Console.WriteLine(int.MinValue);
        Console.WriteLine(int.MaxValue);




        // instead of declaring something like this - int x = 10; int y = 20; int z = 30;    
        //  ----- you can write something like this - int x = 10, y = 20, z = 30;  ----- since they all int 




    }
}
}