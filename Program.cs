using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Game myGame = new Game ("E", "FPS", "ZombCube");

            Console.WriteLine(myGame.Describe());
            myGame.Playgame();
            

            Movie myMovie = new Movie("Inception", "Sci-Fi", "PG-13");
            Console.WriteLine(myMovie.Describe());
            myMovie.Playmovie();








        }
    }
}
