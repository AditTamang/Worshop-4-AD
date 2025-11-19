namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo demo = new ParameterDemo();

            int value = 20;
            demo.Increase(ref value);

            string fullName;
            demo.GetFullName(out fullName);

            int total = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine($"Increased Value: {value}");
        }
    }
}
