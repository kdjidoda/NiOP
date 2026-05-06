using LibraryApp;
using System.Collections.Generic;

namespace LibraryApp
{
    public class Knjiga
    {
        public string Naziv { get; set; }
        public string Autor { get; set; }
        public int Godina { get; set; }


        public Knjiga(string naziv, string autor, int godina)
        {

            Naziv = naziv;
            Autor = autor;
            Godina = godina;
        }
    }
    
}
   