namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int sum = calc.Add(10,20);
            int multiply = calc.Multiply(4,7);

            Console.WriteLine($"the sum value is: " + sum);
            Console.WriteLine($"the multiply value is: " + multiply);
        }
    }
}
