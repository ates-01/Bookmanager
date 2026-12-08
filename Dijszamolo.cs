using static Bookmanager.Betoltes;

namespace Bookmanager
{
    internal class Dijszamolo
    {
        public string valasz;
        public string nev;
        public string cim;
        public int db;
        public int kesedelem = 100;
        public bool kilepes = false;

        public void Szamolas(List<Felhasznalo> betoltottek, Konyv[] konyvek)
        {
            do
            {
                if (betoltottek.Count > 0)
                {
                    int index = 0;

                    DateTime jelenlegiDatum = DateTime.Now;

                    Console.WriteLine("Add meg a kikölcsönzött könyved adatait a visszaadáshoz (saját név, cím, darabszám)!\n\nPélda bemenetre: Gipsz Jakab, A Pál utcai fiúk, 1\n");

                    Console.Write(">>> ");
                    valasz = Console.ReadLine();

                    nev = valasz.Split(", ")[0];

                    try
                    {
                        cim = valasz.Split(", ")[1];

                        int.TryParse(valasz.Split(", ")[2], out int darabszam);

                        db = darabszam;

                        while (index < betoltottek.Count && cim.ToLower() != betoltottek[index].cim.ToLower())
                        {
                            index++;
                        }
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Nem megfelelő adatot adtál meg! Ellenőrizd a bemenetet (saját név, cím, darabszám)!\n");
                        Console.ForegroundColor = ConsoleColor.White;
                    }

                    if (index < betoltottek.Count && db == betoltottek[index].darabszam)
                    {
                        Console.Clear();

                        StreamWriter mentes = new StreamWriter("mentettek.txt");
                        StreamWriter hozzaadas = new StreamWriter("keszlet.txt");

                        for (int i = 0; i < konyvek.Length; i++)
                        {
                            if (konyvek[i].azonosito == konyvek[index].azonosito)
                            {
                                konyvek[index].darabszam += db;

                                hozzaadas.WriteLine($"{konyvek[i].azonosito}, {konyvek[i].cim}, {konyvek[i].darabszam}");
                            }
                            else
                            {
                                hozzaadas.WriteLine($"{konyvek[i].azonosito}, {konyvek[i].cim}, {konyvek[i].darabszam}");
                            }
                        }

                        int ev = betoltottek[index].lejaratiDatum.Year;
                        int honap = betoltottek[index].lejaratiDatum.Month;
                        int nap = betoltottek[index].lejaratiDatum.Day;

                        if (jelenlegiDatum.Year < ev || jelenlegiDatum.Month < honap || jelenlegiDatum.Day < nap)
                        {
                            Console.WriteLine("A késedelmi díjad 0 Ft.\n");
                            Console.Write("A kikölcsönzött könyv(ek) visszaadása megtörtént, nyomj meg egy billentyűt a kilépéshez.");
                        }
                        else
                        {
                            int szorzo = jelenlegiDatum.Day - nap;

                            kesedelem *= szorzo;

                            Console.WriteLine($"A késedelmi díjad {kesedelem} Ft.\n");
                            Console.Write("A kikölcsönzött könyv(ek) visszaadása megtörtént, nyomj meg egy billentyűt a fizetéshez és kilépéshez.");
                        }

                        betoltottek.Remove(betoltottek[index]);

                        foreach (Felhasznalo betoltott in betoltottek)
                        {
                            mentes.WriteLine($"{betoltott.nev}, {betoltott.cim}, {betoltott.darabszam}, {betoltott.lejaratiDatum}");
                        }

                        mentes.Close();
                        hozzaadas.Close();

                        kilepes = true;

                        Console.ReadKey();

                        Console.Clear();
                    }
                    else
                    {
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("A visszaadás sikertelen! Ellenőrizd a bemenetet (saját név, cím, darabszám)!\n");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
                else
                {
                    return;
                }
            } while (kilepes != true);
        }
    }
}