using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Commento da GITHUB
namespace BibliotecaScolastica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome = "BibliotecaScuolaPrimariaMartorano";
            string indirizzo = "Via cerchia di Martorano";
            decimal apertura = 9.30m;
            decimal chiusura = 22.0m;
            Biblioteca bibliotecaScuola = new Biblioteca(nome, indirizzo, apertura, chiusura);

            Console.WriteLine("Benvenuto nella biblioteca scolastica");
            Console.WriteLine("Quali operazioni vuoi fare?");
            Console.WriteLine("1. Aggiungi un libro alla biblioteca\n2. Cerca un libro della biblioteca\n3. Cerca i libri di un autore\n4. Sapere il numero totale di libri\n5. Esci");
            Console.Write("Inserisci qui il numero dell'operazione che vuoi fare: ");

            int risposta = int.Parse(Console.ReadLine());

            switch(risposta)
            {
                case 1:
                    Libro nuovoLibro = Operazione1AggiungiLibro();
                    bibliotecaScuola.AggiungiLibro(nuovoLibro);
                    Console.WriteLine("Libro aggiunto correttamente!");
                    break;

                case 2:
                    string titolo = Operazione2CercaTitoloLibro();
                    bibliotecaScuola.CercaTitoloLibro(titolo);
                    break;
                    
            }
        }

        public static Libro Operazione1AggiungiLibro()
        {
            Console.WriteLine("Inserisci l'autore del nuovo libro:");
            string autore = Console.ReadLine();
            Console.WriteLine("Inserisci il titolo:");
            string titolo = Console.ReadLine();
            Console.WriteLine("Inserisci l'anno di pubblicazione:");
            int anno = int.Parse(Console.ReadLine());
            Console.WriteLine("Inserisci l'editore:");
            string editore = Console.ReadLine();
            Console.WriteLine("Inserisci infine il numero di pagine:");
            int pagine = int.Parse(Console.ReadLine());
            Libro nuovoLibro = new Libro(autore, titolo, anno, editore, pagine);
            return nuovoLibro;
        }

        public static string Operazione2CercaTitoloLibro()
        {
            Console.WriteLine("Inserisci il titolo del libro che vuoi cercare:");
            string titolo = Console.ReadLine();
            return titolo;
        }
    }
}
