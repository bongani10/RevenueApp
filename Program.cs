namespace RevenueApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declare variables
            double revenue = 0.0, cost = 0.0;          //input
            double profit = 0.0;                       //output

            Console.WriteLine("Enter revenue\t");
            revenue = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter cost");
            cost = Convert.ToDouble(Console.ReadLine());

            //program logic
            profit = revenue - cost;

            //display profit
            Console.WriteLine("Profit is \tR" + profit);

        }
    }
}
