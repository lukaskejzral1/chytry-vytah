// Vykreslení budovy a výtahu do konzole
static class Vykresleni
{
    // Nejmenší okno, do kterého se obrázek vejde
    public const int MinSirka = 60;
    public const int MinVyska = 23;

    private const int SirkaRadku = 58;

    public static bool OknoJeDostVelke() =>
        Console.WindowWidth >= MinSirka && Console.WindowHeight >= MinVyska;

    // Překreslí celý obraz. Nemaže konzoli (to by blikalo),
    // jen se vrátí na začátek a staré znaky přepíše novými.
    public static void Vykresli(Vytah vytah, int krok, string zprava)
    {
        Console.SetCursorPosition(0, 0);

        Radek("  CHYTRÝ VÝTAH – ruční ovládání", ConsoleColor.Cyan);
        Radek("");
        Radek("  Patro   Šachta    Přivolání", ConsoleColor.DarkGray);
        Radek("         +-------+", ConsoleColor.DarkGray);

        // Nejvyšší patro je nahoře, proto cyklus běží pozpátku
        for (int patro = Vytah.PocetPater - 1; patro >= 0; patro--)
        {
            VykresliPatro(vytah, patro);
        }

        Radek("         +-------+", ConsoleColor.DarkGray);
        Radek("");
        Radek($"  Krok: {krok}   Patro: {vytah.Patro}   Stav: {PopisStavu(vytah)}");
        Radek($"  Fronta: {vytah.PopisFronty()}");
        Radek($"  Ujetá patra: {vytah.UjetaPatra}");
        Radek("  " + zprava, ConsoleColor.Yellow);
        Radek("  [0-9] přivolat do patra   [K] konec simulace", ConsoleColor.DarkGray);
    }

    private static void VykresliPatro(Vytah vytah, int patro)
    {
        Console.Write($"  {patro,4}   ");
        Pis("|", ConsoleColor.DarkGray);

        if (patro != vytah.Patro)
        {
            Console.Write("       ");
        }
        else if (vytah.DvereOtevrene)
        {
            Pis(" [   ] ", ConsoleColor.Green);
        }
        else
        {
            Pis(" [" + ZnakSmeru(vytah.Smer) + "] ", ConsoleColor.Yellow);
        }

        Pis("|", ConsoleColor.DarkGray);

        string privolani = vytah.JePrivolanoZ(patro) ? "   (*)" : "";
        Pis(privolani.PadRight(SirkaRadku - 18), ConsoleColor.Red);
        Console.WriteLine();
    }

    private static string ZnakSmeru(Smer smer)
    {
        switch (smer)
        {
            case Smer.Nahoru: return " ^ ";
            case Smer.Dolu: return " v ";
            default: return " = ";
        }
    }

    private static string PopisStavu(Vytah vytah)
    {
        if (vytah.DvereOtevrene) return "otevřené dveře";
        if (vytah.Smer == Smer.Nahoru) return "jede nahoru";
        if (vytah.Smer == Smer.Dolu) return "jede dolů";
        return "stojí";
    }

    // Řádek doplněný mezerami, aby přepsal delší text z minulého kroku
    private static void Radek(string text, ConsoleColor? barva = null)
    {
        if (text.Length > SirkaRadku) text = text.Substring(0, SirkaRadku);
        Pis(text.PadRight(SirkaRadku), barva);
        Console.WriteLine();
    }

    private static void Pis(string text, ConsoleColor? barva)
    {
        if (barva != null) Console.ForegroundColor = barva.Value;
        Console.Write(text);
        Console.ResetColor();
    }
}
