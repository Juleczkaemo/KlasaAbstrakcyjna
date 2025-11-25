using System;
using System.Diagnostics.Contracts;

abstract class KontoBankowe
{
    public string NumerKonta { get; private set; }
    public string Wlasciciel { get; private set; }
    public decimal Saldo { get; protected set; }

    public KontoBankowe(string nrkonta,  string wlascicel)
    {
        NumerKonta = nrkonta;
        Wlasciciel = wlascicel;
    }

    public void Wplac(decimal kwota)
    {
        Saldo += kwota;
    }

    public virtual void Wyplac(decimal kwota)
    {
        if (Saldo >= kwota) Saldo -= kwota;
        else Console.WriteLine("Brak srodkow na koncie!");
    }

    public abstract decimal ObliczOprocentowanie();
    
    public virtual void WyswietlInformacje()
    {
        Console.WriteLine($"Numer konta:{NumerKonta} \n Wlasciciel:{Wlasciciel} \n Saldo:{Saldo}");
    }
}

class KontoOszczedniosciowe : KontoBankowe
{
    public KontoOszczedniosciowe(string nrkonta, string wlascicel) : base(nrkonta, wlascicel) {}

    public override decimal ObliczOprocentowanie()
    {
        return Saldo *= 0.05m; 
    }

    public override void WyswietlInformacje()
    {
        Console.WriteLine("Konto oszczednosciowe");
        base.WyswietlInformacje();
    }
}

class KontoStudenckie : KontoBankowe
{
    public KontoStudenckie(string nrkonta, string wlascicel) : base(nrkonta, wlascicel) { }

    public override decimal ObliczOprocentowanie()
    {
        return Saldo *= 0.02m;
    }

    public override void WyswietlInformacje()
    {
        Console.WriteLine("Konto studenckie");
        base.WyswietlInformacje();
    }
}

class KontoFirmowe : KontoBankowe
{
    public KontoFirmowe(string nrkonta, string wlascicel) : base(nrkonta, wlascicel) { }

    public override decimal ObliczOprocentowanie()
    {
        return 0;
    }

    public override void Wyplac(decimal kwota)
    {
        const decimal Prowizja = 2;
        if (Saldo + Prowizja > kwota) Saldo -= kwota + Prowizja;
        else Console.WriteLine("Brak srodkow na koncie!");
    }

    public override void WyswietlInformacje()
    {
        Console.WriteLine("Konto firmowe");
        base.WyswietlInformacje();
    }
}
class Program
{
    static void Main()
    {
        List<KontoBankowe> konta = new List<KontoBankowe>()
        {
            new KontoOszczedniosciowe("1", "Anna"),
            new KontoStudenckie("2", "Andrzej"),
            new KontoFirmowe("3", "Adam")
        };

        Console.WriteLine("Wplacanie 1000 zl na kazde konto...");
        foreach(var konto in konta)
        {
            konto.Wplac(1000);
            Console.WriteLine("Wplacono pomyslnie.");
            konto.WyswietlInformacje();
            Console.WriteLine($"Naliczone oprocentowanie: {konto.ObliczOprocentowanie()}.");
            Console.WriteLine("\n");
        }

        Console.WriteLine("Wyplacanie 100 z konta firmowego...");
        KontoFirmowe firmowe = (KontoFirmowe) konta[2];
        Console.WriteLine("Slado przed:");
        firmowe.WyswietlInformacje();
        Console.WriteLine("\n");
        firmowe.Wyplac(100);
        Console.WriteLine("Slado po:");
        firmowe.WyswietlInformacje();

        Console.ReadLine();
    }
}