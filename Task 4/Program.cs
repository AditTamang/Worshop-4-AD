namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //default constructor
            Player kheladi = new Player();

            //Printing default values 
            Console.WriteLine("Yeah sabai kehaldi ko list haru xa:");
            Console.WriteLine("PLayer Name :" + kheladi.playerName);
            Console.WriteLine("PLayer Health :" + kheladi.health);
            Console.WriteLine("PLayer Level :" + kheladi.level);

            //Creating the parameterized constructor
            Player khatraPlayer = new Player("Adit", 5, 100);

            //Printing parameterized values
            Console.WriteLine("Yeah jhan over khatra player ko details ho:");
            Console.WriteLine(khatraPlayer.playerName);
            Console.WriteLine(khatraPlayer.level);
            Console.WriteLine(khatraPlayer.health);

        }
    }
}
