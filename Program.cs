namespace loomaaia_Puhtejev
{
    internal class Program
    {

        static string failiTee = "loomad.txt";
        static void Main(string[] args)
        {
            List<ILoom> loomaaed = LaadiFailist();
            Console.WriteLine("--- TALLINNA LOOMAAIA TOIDUKALKULAATOR ---");

            while (true)
            {
                Console.WriteLine("1 - Lisa Lõvi | 2 - Lisa Elevant | 3 - Lisa Ahv | 4 - Statistika | 5 - Tee häält | 0 - Lõpeta");
                Console.Write("Valik: ");
                string valik = Console.ReadLine();

                if (valik == "0") break;

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta lõvi kaal: ");
                        double.TryParse(Console.ReadLine(), out double lKaal);
                        Console.Write("Mitu lõvi: ");
                        int.TryParse(Console.ReadLine(), out int lArv);
                        loomaaed.Add(new Lovi(lKaal, lArv));
                        break;
                    case "2":
                        Console.Write("Sisesta elevandi kaal: ");
                        double.TryParse(Console.ReadLine(), out double eKaal);
                        Console.Write("Kihvade pikkus (m): ");
                        double.TryParse(Console.ReadLine(), out double eKihv);
                        Console.Write("Mitu elevanti: ");
                        int.TryParse(Console.ReadLine(), out int eArv);
                        loomaaed.Add(new Elevant(eKaal, eKihv, eArv));
                        break;
                    case "3":
                        Console.Write("Banaanide arv ühele ahvile: ");
                        int.TryParse(Console.ReadLine(), out int aBan);
                        Console.Write("Mitu ahvi: ");
                        int.TryParse(Console.ReadLine(), out int aArv);
                        loomaaed.Add(new Ahv(aBan, aArv));
                        break;
                    case "4":
                        KuvaStatistika(loomaaed);
                        break;
                    case "5":
                        foreach (var l in loomaaed)
                            if (l is IHaalitsev h) h.TeeHaalt();
                        break;
                }
            }
            SalvestaFaili(loomaaed);
            KuvaLopparuanne(loomaaed);
        }
        static void KuvaLopparuanne(List<ILoom> loomaaed)
        {
            Console.WriteLine("--- LÕPPARUANNE ---");
            double kokkuLiha = 0;
            double kokkuTaimne = 0;

            foreach (var loom in loomaaed)
            {
                loom.KuvaInfo();
                if (loom.ToiduTuup == "Liha") kokkuLiha += loom.ArvutaToiduvajadus();
                else kokkuTaimne += loom.ArvutaToiduvajadus();
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Kogu liha vajadus: {kokkuLiha} kg");
            Console.WriteLine($"Kogu taimse toidu vajadus: {kokkuTaimne} kg");
            Console.WriteLine($"kogu loomaia päevane toiduvajadus on: {kokkuLiha + kokkuTaimne} kg.");
        }

        static void KuvaStatistika(List<ILoom> loomaaed)
        {
            if (!loomaaed.Any()) { Console.WriteLine("Loomaaed on tühi!"); return; }

            var max = loomaaed.OrderByDescending(l => l.ArvutaToiduvajadus()).First();
            var min = loomaaed.OrderBy(l => l.ArvutaToiduvajadus()).First();
            var avg = loomaaed.Average(l => l.ArvutaToiduvajadus());

            Console.WriteLine($"--- STATISTIKA ---");
            Console.WriteLine($"Suurim söödik: {max.Nimi} ({max.ArvutaToiduvajadus()} kg)");
            Console.WriteLine($"Väikseim söödik: {min.Nimi} ({min.ArvutaToiduvajadus()} kg)");
            Console.WriteLine($"Keskmine toidukulu looma kohta: {Math.Round(avg, 2)} kg");
        }

        static void SalvestaFaili(List<ILoom> loomaaed)
        {
            List<string> read = loomaaed.Select(l => l.ToFileString()).ToList();
            File.WriteAllLines(failiTee, read);
            Console.WriteLine("Andmed salvestatud faili.");
        }

        static List<ILoom> LaadiFailist()
        {
            List<ILoom> laetud = new List<ILoom>();
            if (!File.Exists(failiTee)) return laetud;

            foreach (string rida in File.ReadAllLines(failiTee))
            {
                string[] osad = rida.Split(';');
                if (osad[0] == "Lovi") laetud.Add(new Lovi(double.Parse(osad[1]), int.Parse(osad[2])));
                if (osad[0] == "Elevant") laetud.Add(new Elevant(double.Parse(osad[1]), double.Parse(osad[2]), int.Parse(osad[3])));
                if (osad[0] == "Ahv") laetud.Add(new Ahv(int.Parse(osad[1]), int.Parse(osad[2])));
            }
            
            return laetud;
        }
    }
}
