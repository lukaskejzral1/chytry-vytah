// Pomocné metody pro bezpečné načítání vstupu od uživatele
static class Vstup
{
    // Načte celé číslo v rozsahu min až max.
    // Ptá se tak dlouho, dokud uživatel nezadá platnou hodnotu.
    public static int NactiCislo(string vyzva, int min, int max)
    {
        while (true)
        {
            Console.Write(vyzva);
            string? text = Console.ReadLine();

            // ReadLine vrací null, když už žádný vstup nepřijde (Ctrl+D).
            // Bez této kontroly by se cyklus točil donekonečna.
            if (text == null)
            {
                Console.WriteLine();
                Console.WriteLine("Vstup byl ukončen, program končí.");
                Environment.Exit(0);
            }

            if (!int.TryParse(text, out int cislo))
            {
                VypisChybu("Nezadali jste celé číslo.");
            }
            else if (cislo < min || cislo > max)
            {
                VypisChybu($"Číslo musí být v rozsahu {min} až {max}.");
            }
            else
            {
                return cislo;
            }
        }
    }

    public static void VypisChybu(string zprava)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  Chyba: " + zprava);
        Console.ResetColor();
    }
}
