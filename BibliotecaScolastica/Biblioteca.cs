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

        public Biblioteca(string nome, string indirizzo, decimal apertura, decimal chiusura)
        {
            Nome = nome;
            Indirizzo = indirizzo;
            Apertura = apertura;
            Chiusura = chiusura;
            Lista = new List<Libro> ();
        }

        public void AggiungiLibro(Libro libro)
        {
            Lista.Add(libro);
        }

        public Libro CercaTitoloLibro(string titolo)
        {
            Libro libroTrovato = Lista.FirstOrDefault();

            for(int i=0; i<Lista.Lenght; i++)
            {
                if(Lista[i].Titolo == titolo)
                {
                    libroTrovato = Lista[i];
                }
            }

            return libroTrovato;
        }
        
        public List<Libro> CercaLibriAutore(string autore)
        {
            Lista<Libro> libriAutore = new Lista<Libro> ();

            for(int i=0;i<Lista.Lenght;i++)
            {
                if (Lista[i].Autore == autore)
                {
                    libriAutore.Add(Lista[i]);
                }
            }

            return libriAutore;
        }

        public int LibriTotali() 
        {
            return Lista.Count;
        }

    }
}
