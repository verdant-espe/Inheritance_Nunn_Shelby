using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Nunn_Shelby
{
    // Inherits classes from Game
    internal class Platformer : Game
    {
        // Takes esrbParam and titleParam and inherits them from Game
        public Platformer(string esrbParam, string titleParam) : base(esrbParam, titleParam)
        {
            Title = titleParam;
            Esrb = esrbParam;
        }
        // Returns a string that describes the game's title and ESRB rating
        public override string Describe()
        {
            return $"{Title} is a platformer game rated {Esrb}!";
        }
    }
}
