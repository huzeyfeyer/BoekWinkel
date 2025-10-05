using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoekWinkel
{
    public class Bestelling<T> where T : Boek
    {
        // Static teller to generate unique order numbers
        private static int teller = 1;

        // Properties
        public int Id { get; private set; }
        public T Item { get; set; }
        public DateTime Datum { get; set; }
        public int Aantal { get; set; }
        public int AbonnementMaanden { get; set; } 

        public event EventHandler<string> BestellingGeplaatst;

        public Bestelling(T item, int aantal, int abonnementMaanden = 0)
        {
           teller ++;
            Id = teller;
            Item = item;
            Datum = DateTime.Now;
            Aantal = aantal;
            AbonnementMaanden = abonnementMaanden;
           
        }

        public (string isbn, int aantal, decimal totaal) BestellingInfo()
        {
            decimal totaalPrijs;

            if (Item is Tijdschrift && AbonnementMaanden > 0)
            {
                totaalPrijs = Item.Prijs * Aantal * AbonnementMaanden ; 
            }
            else
            {
                totaalPrijs = Item.Prijs * Aantal;
            }

            string info = $"Bestelling ID: {Id}, ISBN: {Item.Isbn}, Aantal: {Aantal}, Totaalprijs: {totaalPrijs:C}";

            if (BestellingGeplaatst != null)
            {
                BestellingGeplaatst(this, info);
            }

            return (Item.Isbn, Aantal, totaalPrijs);
        }





    }
}
