using System;
using System.Collections.Generic;

namespace OOP
{
    public class Koolihaldus
    {
        // Kapseldatud list
        private List<Isik> inimesed = new List<Isik>();

        public void LisaInimene(Isik isik)
        {
            inimesed.Add(isik);
        }

        public void LisaInimene(List<Isik> isikud)
        {
            inimesed.AddRange(isikud);
        }

        public void KuvaKõik()
        {
            Console.WriteLine("\n--- KOOLI NIMEKIRI ---");
            foreach (var isik in inimesed)
            {
                // Polümorfism teeb siin imesid! 
                // C# teab ise, kas käivitada Õpetaja või Õpilase Kirjelda() meetod.
                Console.WriteLine(isik.Kirjelda());
            }
        }

        // ül9
        public void KuvaAinultÕpilased()
        {
            Console.WriteLine("\n--- AINULT ÕPILASED ---");
            foreach (var isik in inimesed)
            {
                if (isik is Õpilane õpilane)
                {
                    Console.WriteLine(õpilane.Kirjelda());
                }
            }
        }

        // 1. Otsing nime järgi (võtab vastu stringi)
        public void Otsi(string otsitavNimi)
        {
            Console.WriteLine($"\nOtsime nime: {otsitavNimi}");
            bool leitud = false;

            foreach (var isik in inimesed)
            {
                if (isik.Nimi.Contains(otsitavNimi))
                {
                    Console.WriteLine(isik.Kirjelda());
                    leitud = true;
                }
            }

            if (!leitud)
            {
                Console.WriteLine("Kedagi ei leitud.");
            }
        }

        // 2. Otsing nimekirjas numbri/sünniaasta järgi (sama nimi, aga võtab vastu int)
        public void Otsi(int sünniaasta)
        {
            Console.WriteLine($"\nOtsime kedagi, kes on sündinud aastal: {sünniaasta}");
            bool leitud = false;

            foreach (var isik in inimesed)
            {
                if (isik.Sünniaasta == sünniaasta)
                {
                    Console.WriteLine(isik.Kirjelda());
                    leitud = true;
                }
            }

            if (!leitud)
            {
                Console.WriteLine("Kedagi ei leitud.");
            }
        }

        public void SalvestaFaili(string failinimi)
        {
            using (StreamWriter kirjutaja = new StreamWriter(failinimi))
            {
                foreach (Isik isik in inimesed)
                {
                    isik.Kirjelda();
                    kirjutaja.WriteLine(isik.Kirjelda());
                }
            }
        }
    }
}
