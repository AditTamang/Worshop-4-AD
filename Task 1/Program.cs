namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creating 1st object
            Student student1 = new Student();
            student1.name = "Adit";
            student1.age = 22;
            student1.course = "B.Tech";

            //Creating the 2nd object
            Student student2 = new Student();
            student2.name = "Tamang";
            student2.age = 21;
            student2.course = "BIT";

            // Display fields of both objects
            Console.WriteLine("Student 1 Details:");
            Console.WriteLine("Name: " + student1.name);
            Console.WriteLine("Age: " + student1.age);
            Console.WriteLine("Course: " + student1.course);

            Console.WriteLine();

            Console.WriteLine("Student 2 Details:");
            Console.WriteLine("Name: " + student2.name);
            Console.WriteLine("Age: " + student2.age);
            Console.WriteLine("Course: " + student2.course);

            Console.WriteLine();

            Console.WriteLine("We study in the :" + Student.collegeName);
        }   
    }
}
