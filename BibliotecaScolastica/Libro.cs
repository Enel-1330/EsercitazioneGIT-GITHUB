using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaScolastica
{
    internal class Libro
    {
        public string Autore {  get; set; }
        public string Titolo { get; set; }
        public int DataPubblicazione {  get; set; }
        public string Editore { get; set; }
        public int Pagine { get; set; }

        public Libro(string autore, string titolo, int data, string editore, int pagine) 
        {
            Autore = autore;
            Titolo = titolo;
            DataPubblicazione = data;
            Editore = editore;
            Pagine = pagine;
        }

        public override string ToString()
        {
            return $"{Autore}; {Titolo}; {DataPubblicazione}; {Editore}; {Pagine}";
        }

        public int readingTime(Libro libro)
        {
            int tempoLettura = 1;

            if(libro.Pagine >= 100 &&  libro.Pagine <=200)
            {
                tempoLettura = 2;
            } else if(libro.Pagine >= 200)
            {
                tempoLettura = 3;
            }

            return tempoLettura;
        }
    }
}
