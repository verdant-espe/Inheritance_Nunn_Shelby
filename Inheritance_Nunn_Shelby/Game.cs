using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Nunn_Shelby
{
    abstract class Game
    {
        // Creates a string parameter for the game's esrb with get and set methods
        public string Esrb { get; set; }

        // Creates a string parameter for the game's title with get and set methods
        public string Title { get; set; }

        // Assigns properties to Esrb and Title
        public Game(string esrbParam, string titleParam)
        {
            Esrb = esrbParam;
            Title = titleParam;
        }

        // Prints out a message to the console
        public void PlayGame()
        {
            Console.WriteLine($"{Title} is Starting!");
        }

        // Returns a string value
        public abstract string Describe();
    }
}
