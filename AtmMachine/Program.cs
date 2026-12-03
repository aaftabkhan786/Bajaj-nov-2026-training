using AtmMachine;

class Program
{
    static void Main(string[] args)
    {
        User test = new User(123, 1000, false);
        test.ifOpted += opted;
        test.IfNotOpted += notOpted;
        test.withdrawMoney();

    }





    public static void opted()
    {
        Console.WriteLine("Money withdrawn");
    }

    public static void notOpted()
    {
        Console.WriteLine("Not Opted for service");
    }

}