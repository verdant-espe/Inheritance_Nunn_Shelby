namespace Inheritance_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creates an object for game genre and passes it through Title and Esrb
            Platformer myPlat = new Platformer("E10+", "Klonoa");

            // Calls Describe on game genre object 
            Console.WriteLine(myPlat.Describe());

            // Calls PlayGame on game genre object
            myPlat.PlayGame();
        }
    }
}
