using System;
using System.Collections.Generic;
using System.Text;

namespace loomaaia_Puhtejev
{
    public class Lovi : ILoom, IHaalitsev
    {
        public string Nimi => "Lõvi";
        public string ToiduTuup => "Liha";
        public double Kaal { get; set; }
        public int Kogus { get; set; }

        public Lovi(double kaal, int kogus = 1)
        {
            Kogus = kogus > 0 ? kogus : 1;
            if (kaal <= 0 || kaal >= 400)
            {
                Console.WriteLine("Vigane kaal! Määraksin vaikimisi 150kg.");
                Kaal = 150;
            }
            else Kaal = kaal;
        }

        public double ArvutaToiduvajadus() => (Kaal * 0.05) * Kogus;

        public void KuvaInfo() =>
            Console.WriteLine($"[{Nimi}] Arv: {Kogus}, Kaal: {Kaal}kg, Sööb: {ArvutaToiduvajadus()}kg liha.");

        public void TeeHaalt() => Console.WriteLine("Lõvi: Raaur!");

        public string ToFileString() => $"Lovi;{Kaal};{Kogus}";
    }

    public class Elevant : ILoom
    {
        public string Nimi => "Elevant";
        public string ToiduTuup => "Taimne";
        public double Kaal { get; set; }
        public double KihvadePikkus { get; set; }
        public int Kogus { get; set; }

        public Elevant(double kaal, double kihvad, int kogus = 1)
        {
            Kogus = kogus > 0 ? kogus : 1;
            if (kaal <= 0 || kaal >= 10000)
            {
                Console.WriteLine("Vigane kaal! Määraksin vaikimisi 2500kg.");
                Kaal = 2500;
            }
            else Kaal = kaal;

            if (kihvad <= 0 || kihvad >= 10)
            {
                Console.WriteLine("Vigane pikkus! Määraksin vaikimisi 3 meetrit.");
                KihvadePikkus = 3;
            }
            else KihvadePikkus = kihvad;
        }

        public double ArvutaToiduvajadus() => ((Kaal * 0.10) + (KihvadePikkus * 20)) * Kogus;

        public void KuvaInfo() =>
            Console.WriteLine($"[{Nimi}] Arv: {Kogus}, Kaal: {Kaal}kg, Kihvad: {KihvadePikkus}m, Sööb: {ArvutaToiduvajadus()}kg rohtu.");

        public string ToFileString() => $"Elevant;{Kaal};{KihvadePikkus};{Kogus}";
    }

    public class Ahv : ILoom, IHaalitsev
    {
        public string Nimi => "Ahv";
        public string ToiduTuup => "Taimne";
        public int BanaanideArv { get; set; }
        public int Kogus { get; set; }

        public Ahv(int banaanid, int kogus = 1)
        {
            Kogus = kogus > 0 ? kogus : 1;
            if (banaanid <= 0)
            {
                Console.WriteLine("Vigane banaanide arv! Määraksin 1tk.");
                banaanid = 1;
            }
            else BanaanideArv = banaanid;
        }

        public double ArvutaToiduvajadus() => (BanaanideArv * 0.2) * Kogus;

        public void KuvaInfo() =>
            Console.WriteLine($"[{Nimi}] Arv: {Kogus}, Banaane: {BanaanideArv}tk, Sööb: {ArvutaToiduvajadus()}kg puuvilju.");

        public void TeeHaalt() => Console.WriteLine("Ahv: Uu-uu-aa-aa!");

        public string ToFileString() => $"Ahv;{BanaanideArv};{Kogus}";
    }
}
