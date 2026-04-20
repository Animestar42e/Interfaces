using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
  class Movie : IGenre
    {

        public new string Esrb { get; set; }
        public new string Genre { get; set; }
        public new string Title { get; set; }

        public Movie(string title, string genre, string esrb)
        {
            Title = title;
            Genre = genre;
            Esrb = esrb;
        }

        public void Playmovie()
        {
            Console.WriteLine($"Playing {Title}...");
        }






        public new string Describe()
        {
            return $"{Title} is a {Genre} movie rated {Esrb}.";
        }


    }
}
