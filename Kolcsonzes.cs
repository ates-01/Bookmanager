using static Bookmanager.Betoltes;

namespace Bookmanager
{
    public struct Felhasznalo
    {
        public string nev;
        public string cim;
        public int darabszam;
        public DateTime lejaratiDatum;
    }

    internal class Kolcsonzes
    {
        public string valasz;
        public string id;
        public string nev;
        public int db;
        public DateTime kolcsonzesiDatum = DateTime.Now;
        public bool kilepes = false;

        Pult menu = new Pult();
        Betoltes ellenorzes = new Betoltes();

        public void Kolcsonzo(Konyv[] konyvek, Felhasznalo felhasznalok, List<Felhasznalo> betoltottek)
        {
            do
            {
                menu.Konyvlista(konyvek);
                ellenorzes.Mentettek(betoltottek, felhasznalok);

                DateTime jelenlegiDatum = DateTime.Now;

                Console.WriteLine("Beléptél a könyvkölcsönző módba. Válaszd ki a kölcsönözni kívánt könyvet (azonosító, saját név, darabszám, kölcsönzés határideje)!\n\nPélda bemenetre: K-1, Gipsz Jakab, 1, 2020.01.01.\n");

                Console.Write(">>> ");
                valasz = Console.ReadLine();

                id = valasz.Split(", ")[0];

                try
                {
                    nev = valasz.Split(", ")[1];

                    int.TryParse(valasz.Split(", ")[2], out int darabszam);
                    DateTime.TryParse(valasz.Split(", ")[3], out DateTime datum);

                    db = darabszam;
                    kolcsonzesiDatum = datum;
                }
                catch (IndexOutOfRangeException)
                {
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nem megfelelő adatot adtál meg! Ellenőrizd a bemenetet (azonosító, saját név, darabszám, kölcsönzés határideje)!\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }

                string ideiglenes = "";

                int index = 0;

                while (index < konyvek.Length && id.ToLower() != konyvek[index].azonosito.ToLower())
                {
                    index++;
                }

                if (index < konyvek.Length && db <= konyvek[index].darabszam && db > 0 && kolcsonzesiDatum > jelenlegiDatum)
                {
                    Console.Clear();

                    StreamWriter mentes = new StreamWriter("mentettek.txt");
                    StreamWriter levonas = new StreamWriter("keszlet.txt");

                    for (int i = 0; i < konyvek.Length; i++)
                    {
                        if (konyvek[i].azonosito == konyvek[index].azonosito)
                        {
                            konyvek[index].darabszam--;

                            levonas.WriteLine($"{konyvek[i].azonosito}, {konyvek[i].cim}, {konyvek[i].darabszam}");
                        }
                        else
                        {
                            levonas.WriteLine($"{konyvek[i].azonosito}, {konyvek[i].cim}, {konyvek[i].darabszam}");
                        }
                    }

                    felhasznalok.nev = nev;
                    felhasznalok.cim = konyvek[index].cim;
                    felhasznalok.darabszam = db;
                    felhasznalok.lejaratiDatum = kolcsonzesiDatum;

                    betoltottek.Add(felhasznalok);

                    Console.WriteLine($"Sikeresen kikölcsönöztél a(z) {konyvek[index].cim} című könyvből {felhasznalok.darabszam} darabot {felhasznalok.lejaratiDatum.Day - jelenlegiDatum.Day} napra!\n");
                    Console.Write("A tranzakció naplózása megtörtént, nyomj meg egy billentyűt a kilépéshez.");

                    foreach (Felhasznalo betoltott in betoltottek)
                    {
                        mentes.WriteLine($"{betoltott.nev}, {betoltott.cim}, {betoltott.darabszam}, {betoltott.lejaratiDatum}");
                    }

                    mentes.Close();
                    levonas.Close();

                    kilepes = true;

                    Console.ReadKey();

                    Console.Clear();
                }
                else
                {
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("A kölcsönzés sikertelen! Ellenőrizd a bemenetet (azonosító, saját név, darabszám, kölcsönzés határideje)!\n");
                    Console.ForegroundColor = ConsoleColor.White;

                }
            } while (kilepes != true);
        }
    }
}