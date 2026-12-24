// Směr, kterým se kabina právě pohybuje
enum Smer
{
    Stoji,
    Nahoru,
    Dolu
}

// Stav a pravidla pohybu výtahu.
// Třída nic nevypisuje, o zobrazení se stará třída Vykresleni.
class Vytah
{
    public const int PocetPater = 10;   // patra 0 až 9
    public const int VychoziPatro = 0;

    public int Patro { get; private set; } = VychoziPatro;
    public Smer Smer { get; private set; } = Smer.Stoji;
    public bool DvereOtevrene { get; private set; }
    public int UjetaPatra { get; private set; }

    // Přivolání v pořadí, v jakém přišla. Na začátku je patro, kam výtah právě jede.
    private readonly List<int> fronta = new List<int>();

    public int DelkaFronty => fronta.Count;

    public bool JePrivolanoZ(int patro) => fronta.Contains(patro);

    public string PopisFronty() =>
        fronta.Count == 0 ? "prázdná" : string.Join(" -> ", fronta);

    // Zařadí patro do fronty. Vrátí false, pokud už v ní je.
    public bool Privolej(int patro)
    {
        if (patro < 0 || patro >= PocetPater || fronta.Contains(patro))
        {
            return false;
        }

        fronta.Add(patro);
        return true;
    }

    // Jeden krok simulace: výtah buď zavře dveře, otevře dveře,
    // nebo popojede o jedno patro. Nikdy nejede s otevřenými dveřmi.
    public void Krok()
    {
        if (DvereOtevrene)
        {
            DvereOtevrene = false;
            return;
        }

        if (fronta.Count == 0)
        {
            Smer = Smer.Stoji;
            return;
        }

        int cil = fronta[0];

        if (Patro == cil)
        {
            DvereOtevrene = true;
            Smer = Smer.Stoji;
            fronta.RemoveAt(0);
        }
        else if (cil > Patro)
        {
            Smer = Smer.Nahoru;
            Patro++;
            UjetaPatra++;
        }
        else
        {
            Smer = Smer.Dolu;
            Patro--;
            UjetaPatra++;
        }
    }
}
