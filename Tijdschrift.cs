using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoekWinkel
{
    public class Tijdschrift : Boek
    {
        public Verschijningsperiode Periode { get; set; }
        public Tijdschrift(string isbn, string naam, string uitgever, decimal prijs, Verschijningsperiode periode)
            : base(isbn, naam, uitgever, prijs)
        {
            Periode = periode;
        }

        // Override ToString method
        public override string ToString()
        {
            return $"{base.ToString()}, verschijningsperiode: {Periode}";
        }

        // Override Lees method
        public override void Lees()
        {
            base.Lees();
            Console.WriteLine("Geef verschijningsperiode van het tijdschrift ( 1 = Dagelijks, 2 = Wekelijks, 3 = Maandelijks):");
            
            if (int.TryParse(Console.ReadLine(), out int periodeInt) && Enum.IsDefined(typeof(Verschijningsperiode), periodeInt))
            {
                Periode = (Verschijningsperiode)periodeInt;
            }
            else
            {
                Console.WriteLine("Ongeldige invoer. Standaardwaarde 'Maandelijks' wordt gebruikt.");
                Periode = Verschijningsperiode.Maandelijks;
            }

        }


    }
}
