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
    }
}