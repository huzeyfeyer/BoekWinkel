using System.Text;



namespace BoekWinkel
{
    public class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            // Create a Boek object
            Boek boek = new Boek("978-3-16-148410-0", "C# Programming", "TechBooks", 45.99m);

            // Create a Tijdschrift object
            Tijdschrift tijdschrift = new Tijdschrift("978-1-23-456789-0", "Tech Monthly", "TechMag", 12.99m, Verschijningsperiode.Maandelijks);

            List<Boek> voorraad = new List<Boek> { boek, tijdschrift };

            bool doorgaan = true;

            while (doorgaan)
            {
                Console.WriteLine("\n--- Boeken en Tijdschriften Winkel ---");
                for (int i = 0; i < voorraad.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {voorraad[i]}");
                }

                Console.WriteLine("5. Nieuw Boek of Tijdschrift toevoegen");
                Console.WriteLine("0. Afsluiten");
                Console.Write("Maak een keuze: ");
                string keuze = Console.ReadLine();

                if (keuze == "0")
                {
                    doorgaan = false;
                    continue;
                }

                if (keuze == "5")
                {
                    Console.WriteLine(" 1= Boek , 2 = Tijdschrift");
                    string typeKeuze = Console.ReadLine();
                    if (typeKeuze == "1")
                    {
                        Boek nieuwBoek = new Boek("", "", "", 5);
                        nieuwBoek.Lees();
                        voorraad.Add(nieuwBoek);
                    }
                    else if (typeKeuze == "2")
                    {
                        Tijdschrift nieuwTijdschrift = new Tijdschrift("", "", "", 5, Verschijningsperiode.Wekelijks);
                        nieuwTijdschrift.Lees();
                        voorraad.Add(nieuwTijdschrift);
                    }
                    else
                    {
                        Console.WriteLine("Ongeldige keuze.");
                    }
                    continue;



                }

                if (!int.TryParse(keuze, out int index) || index < 1 || index > voorraad.Count)
                {
                    Console.WriteLine("Ongeldige keuze, probeer het opnieuw.");
                    continue;
                }

                Boek geselecteerdItem = voorraad[index - 1];

                Console.Write("Aantal te bestellen: ");
                if (!int.TryParse(Console.ReadLine(), out int aantal) || aantal <= 0)
                {
                    Console.WriteLine("Ongeldig aantal, probeer het opnieuw.");
                    continue;
                }

                if (geselecteerdItem is Tijdschrift tijdschriftItem)
                {
                    Console.Write("Abonnement maanden (0 voor geen abonnement): ");
                    int maanden;
                    int.TryParse(Console.ReadLine(), out maanden);

                    Bestelling<Tijdschrift> bestelling = new Bestelling<Tijdschrift>(tijdschriftItem, aantal, maanden);
                    bestelling.BestellingGeplaatst += ToonBevestiging;
                    var info = bestelling.BestellingInfo();
                    Console.WriteLine($"Besteld: ISBN {info.isbn}, Aantal: {info.aantal}, Totaal: {info.totaal:C}");

                }
                else
                {
                    Bestelling<Boek> bestelling = new Bestelling<Boek>(geselecteerdItem, aantal);
                    bestelling.BestellingGeplaatst += ToonBevestiging;
                    var info = bestelling.BestellingInfo();
                    Console.WriteLine($"Besteld: ISBN {info.isbn}, Aantal: {info.aantal}, Totaal: {info.totaal:C}");

                }

            }

            Console.WriteLine("\n Tot ziens!");

        }

        static void ToonBevestiging(object sender, string bericht)
        {
            Console.WriteLine($"[Bevestiging] {bericht}");


        }

    }

    
}
