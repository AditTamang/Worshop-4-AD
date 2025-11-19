namespace Task_5
{
    
    public enum DayType
    {
        Weekday,
        Weekend
    }

    public record Book(string title, string author, double price);

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the day of the week ");
            string userInput = Console.ReadLine().ToLower();

        if(userInput == "Friday" || userInput == "Saturday")
            {
                Console.WriteLine("It is: " + DayType.Weekend);
            }
            else
            {
                Console.WriteLine("It is: " + DayType.Weekday);
            }

            Book obj1 = new Book("C# Basics", "Kashiraj Tamang", 500);

            //yedi value change garnu paryo bhane chai with bhanera use garne
            Book obj2 = obj1 with { title =  "Advanced C#" , price = 999};

            //Print the value of first object
            Console.WriteLine("First Book:");
            Console.WriteLine(obj1);

            // Deconstruct second Book
            var (title, author, price) = obj2;

            Console.WriteLine("Second Book lai Deconstructed abho:");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: " + price);

        }
    }
}
