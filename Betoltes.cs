namespace Bookmanager
{
    internal class Betoltes
    {
        public struct Konyv
        {
            public string azonosito;
            public string cim;
            public int darabszam;
        }

        public void Inditopult(string[] keszlet, Konyv[] konyvek)
        {
            try
            {
                for (int i = 0; i < keszlet.Length; i++)
                {
                    konyvek[i].azonosito = keszlet[i].Split(", ")[0];
                    konyvek[i].cim = keszlet[i].Split(", ")[1];

                    try
                    {
                        konyvek[i].darabszam = Convert.ToInt16(keszlet[i].Split(", ")[2]);
                    }
                    catch (FormatException)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Nem megfelelő a bemeneti karakterlánc formátuma.\n");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.Write("Nyomjon meg egy billentyűt a kilépéshez.");
                    }
                }
            }
            catch (IOException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A fájl nem található.\n");
                Console.ForegroundColor = ConsoleColor.White;

                Console.Write("Nyomjon meg egy billentyűt a kilépéshez.");
            }
        }

        public void Mentettek(List<Felhasznalo> betoltottek, Felhasznalo felhasznalok)
        {
            try
            {
                string[] mentettek = File.ReadAllLines("mentettek.txt");

                betoltottek.Clear();

                for (int i = 0; i < mentettek.Length; i++)
                {
                    felhasznalok.nev = mentettek[i].Split(", ")[0];
                    felhasznalok.cim = mentettek[i].Split(", ")[1];
                    felhasznalok.darabszam = Convert.ToInt16(mentettek[i].Split(", ")[2]);
                    felhasznalok.lejaratiDatum = Convert.ToDateTime(mentettek[i].Split(", ")[3]);

                    betoltottek.Add(felhasznalok);
                }
            }
            catch (IOException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Még nem kölcsönzötél ki könyvet. A legelső kölcsönzés után tudod lekérni az adatokat.\n");
                Console.ForegroundColor = ConsoleColor.White;
            }

            if (betoltottek.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Még nem kölcsönzötél ki könyvet. A legelső kölcsönzés után tudod lekérni az adatokat.\n");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}