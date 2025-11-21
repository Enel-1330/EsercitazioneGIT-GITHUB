using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaScolastica
{
    internal class Biblioteca
    {
        public string Nome {  get; private set; }
        public string Indirizzo { get; private set; }
        public decimal Apertura { get; private set; }
        public decimal Chiusura { get; private set; }
        
        public List<Libro> Lista { get; private set; }

        
    }
}
