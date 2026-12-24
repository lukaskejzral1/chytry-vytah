// =====================================================================
//  Chytrý výtah
//  Semestrální projekt – konzolová aplikace v C#
//
//  Simulace výtahu v budově s deseti podlažími (0 až 9).
// =====================================================================

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Hlavní cyklus programu: po každé simulaci se vrátíme do menu
        bool bezi = true;
        while (bezi)
        {
            Console.Clear();
            VypisHlavicku();

            Console.WriteLine("1 – Ruční ovládání výtahu");
            Console.WriteLine("0 – Konec");
            Console.WriteLine();

            int volba = Vstup.NactiCislo("Vyberte možnost: ", 0, 1);

            switch (volba)
            {
                case 1:
                    Simulace.SpustRucni();
                    Console.WriteLine();
                    Console.Write("Pro návrat do menu stiskněte Enter.");
                    Console.ReadLine();
                    break;
                case 0:
                    bezi = false;
                    break;
            }
        }

        Console.WriteLine("Program ukončen. Na shledanou!");
    }

    static void VypisHlavicku()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==============================================");
        Console.WriteLine("                CHYTRÝ VÝTAH");
        Console.WriteLine("==============================================");
        Console.ResetColor();
        Console.WriteLine();
    }
}
