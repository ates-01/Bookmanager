using static Bookmanager.Betoltes;

namespace Bookmanager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;

            string[] keszlet = File.ReadAllLines("keszlet.txt");

            Konyv[] konyvek = new Konyv[keszlet.Length];
            Felhasznalo felhasznalok = new Felhasznalo();

            List<Felhasznalo> betoltottek = new List<Felhasznalo>();

            Betoltes inditas = new Betoltes();
            Pult menu = new Pult();
            Kolcsonzes kolcsonzo = new Kolcsonzes();
            Dijszamolo szamolo = new Dijszamolo();

            inditas.Inditopult(keszlet, konyvek);

            do
            {
                menu.Menu();

                switch (menu.valasz)
                {
                    case "segítség":
                        Console.Clear();

                        menu.Parancsok();

                        break;

                    case "könyvlista":
                        Console.Clear();

                        menu.Konyvlista(konyvek);

                        break;

                    case "kölcsönzés":
                        Console.Clear();

                        kolcsonzo.Kolcsonzo(konyvek, felhasznalok, betoltottek);

                        break;

                    case "lekérés":
                        Console.Clear();

                        inditas.Mentettek(betoltottek, felhasznalok);
                        menu.Lekeres(betoltottek);

                        break;

                    case "visszaadás":
                        Console.Clear();

                        inditas.Mentettek(betoltottek, felhasznalok);
                        szamolo.Szamolas(betoltottek);

                        break;

                    case "kilépés":
                            Console.Clear();

                            Console.Write("Nyomj meg egy billentyűt a kilépéshez.");

                            break;

                        default:
                            Console.Clear();

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Nem megfelelő parancsot adtál meg!\n");
                            Console.ForegroundColor = ConsoleColor.White;

                            break;
                        }
            } while (menu.valasz != "kilépés");

            Console.ReadKey();
        }
    }
}