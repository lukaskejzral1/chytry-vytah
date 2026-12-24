// Průběh simulace: čte klávesy, posouvá výtah a překresluje obraz
static class Simulace
{
    public static void SpustRucni()
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Vstup.VypisChybu("Animace potřebuje skutečné okno konzole.");
            return;
        }

        if (!Vykresleni.OknoJeDostVelke())
        {
            Vstup.VypisChybu("Okno konzole je malé, zvětšete ho alespoň na " +
                             $"{Vykresleni.MinSirka} x {Vykresleni.MinVyska} znaků.");
            return;
        }

        int rychlost = Vstup.NactiCislo("Rychlost (1 = pomalá, 2 = střední, 3 = rychlá): ", 1, 3);

        // Délka jednoho kroku v milisekundách pro rychlost 1, 2 a 3
        int[] prodlevy = { 1000, 600, 250 };
        int prodleva = prodlevy[rychlost - 1];

        Vytah vytah = new Vytah();
        string zprava = "Přivolejte výtah klávesou 0 až 9.";
        int krok = 0;
        bool bezi = true;

        Console.Clear();
        Console.CursorVisible = false;

        while (bezi)
        {
            // Zpracujeme všechny klávesy stisknuté od minulého kroku.
            // KeyAvailable zajistí, že program na klávesu nečeká.
            while (bezi && Console.KeyAvailable)
            {
                ConsoleKeyInfo klavesa = Console.ReadKey(true);

                if (klavesa.Key == ConsoleKey.K)
                {
                    bezi = false;
                }
                else
                {
                    zprava = ZpracujPrivolani(vytah, klavesa.KeyChar);
                }
            }

            if (!bezi) break;

            if (!Vykresleni.OknoJeDostVelke())
            {
                // Uživatel okno během simulace zmenšil: počkáme, až ho zvětší
                Console.Clear();
                Console.Write("Zvětšete okno konzole.");
                Thread.Sleep(prodleva);
                Console.Clear();
                continue;
            }

            Vykresleni.Vykresli(vytah, krok, zprava);
            Thread.Sleep(prodleva);
            vytah.Krok();
            krok++;
        }

        Console.CursorVisible = true;
        Console.WriteLine();
        Console.WriteLine($"  Simulace ukončena. Výtah ujel {vytah.UjetaPatra} pater za {krok} kroků.");
    }

    // Vyhodnotí stisknutou klávesu a vrátí zprávu pro uživatele
    private static string ZpracujPrivolani(Vytah vytah, char znak)
    {
        if (!int.TryParse(znak.ToString(), out int patro))
        {
            return "Neplatná klávesa. Použijte 0 až 9 nebo K.";
        }

        return vytah.Privolej(patro)
            ? $"Výtah přivolán do patra {patro}."
            : $"Patro {patro} už ve frontě je.";
    }
}
