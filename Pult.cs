using static Bookmanager.Betoltes;

namespace Bookmanager
{
    internal class Pult
    {
        public string valasz;
        private string[] lehetosegek = ["könyvlista", "kölcsönzés", "lekérés", "visszaadás", "kilépés"];

        public string Menu()
        {
            Console.WriteLine("Üdvözöl a Bookmanager, a te elsőszámú könyvkölcsönző felületed! Boltunkban az összes könyv alap kölcsönzési ára 1000 Ft, a késedelmi díj naponta plusz 100 Ft-tal kerül elszámolásra.\n\nKezdésnek használd a 'segítség' kulcsszót az elérhető parancsok lekéréséhez.\n");

            Console.Write(">>> ");
            valasz = Console.ReadLine();

            return valasz;
        }

        public void Parancsok()
        {
            Console.WriteLine("Az alábbi parancsok közül tudsz választani:\n");

            foreach (string lehetoseg in lehetosegek)
            {
                Console.WriteLine($">>> {lehetoseg}");
            }

            Console.WriteLine();
        }

        public void Konyvlista(Konyv[] konyvek)
        {
            Console.WriteLine("A választható könyvek listája (azonosító, cím, darabszám):\n");

            foreach (Konyv konyv in konyvek)
            {
                Console.WriteLine($"{konyv.azonosito}, {konyv.cim}, {konyv.darabszam}");
            }

            Console.WriteLine();
        }

        public void Lekeres(List<Felhasznalo> betoltottek)
        {
            if (betoltottek.Count > 0)
            {
                Console.WriteLine("A kikölcsönzött könyvek listája (cím, darabszám, kölcsönzés határideje):\n");

                foreach (Felhasznalo kolcsonzott in betoltottek)
                {
                    Console.WriteLine($">>> {kolcsonzott.cim}, {kolcsonzott.darabszam}, {kolcsonzott.lejaratiDatum}");
                }

                Console.WriteLine();
            }
            else
            {
                return;
            }
        }
    }
}