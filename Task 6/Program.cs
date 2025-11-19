namespace Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter marks: ");
            bool isMarkedValid = int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total :");
            bool isTotalValid = int.TryParse(Console.ReadLine(), out int total);

            if(!isMarkedValid || !isTotalValid || total == 0)
            {
                Console.WriteLine("Invalid input. Please enter valid integers for marks and total.");
                return;
            }

            double percentage = (double)marks / (double)total * 100;
            //double percentage = (double)marks / total * 100;
            
            Console.WriteLine($"Percentage: {percentage}%");

        }
    }
}



// Why is the output incorrect?
// => The output is incorrect because both marks and total is in Integer and it tries to perform division operation which results in integer division and hence the decimal part is lost.


// How can we correct the program?
// => We can correct the program by making either both the marks and total be to double datatypes or either any one of them while calculating.