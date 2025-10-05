using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoekWinkel
{
    public class Boek
    {

        public string Isbn { get; set; }
        public string Naam { get; set; }
        public string Uitgever { get; set; }

        public decimal Prijs
        {
            get { return _prijs; }
            set
            {
                if (value < 5m)
                {
                    _prijs = 5m;
                }
                else if (value > 50m)
                {
                    _prijs = 50m;
                }
                else
                {
                    _prijs = value;

                }

            }
        }
        private decimal _prijs;

        // Constructor
        public Boek(string isbn, string naam, string uitgever, decimal prijs)
        {
            Isbn = isbn;
            Naam = naam;
            Uitgever = uitgever;
            Prijs = prijs;
        }

       

        // Override ToString method
        public override string ToString()
        {
            return $"{Naam} ({Isbn}), uitgever: {Uitgever}, prijs: {Prijs:C}";
        }

        public virtual void Lees()
        {
            Console.WriteLine("Geef naam van het boek:");
            Naam = Console.ReadLine();
            Console.WriteLine("Geef uitgever van het boek:");
            Uitgever = Console.ReadLine();
            Console.WriteLine("Geef prijs van het boek (5-50) :");
            try
            {
                Prijs = Convert.ToDecimal(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ongeldige prijs, standaardprijs 5 euro wordt ingesteld.");
                Prijs = 5m;
            }
            Console.WriteLine("Geef ISBN van het boek:");
            Isbn = Console.ReadLine();
        }

    }
}
