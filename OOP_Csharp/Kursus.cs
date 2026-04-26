using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    // ül10
    public class Kursus
    {
        public string Nimi { get; set; }
        public Õpetaja VastutavÕpetaja { get; set; }

        public void KuvaInfo()
        {
            Console.WriteLine($"Kursus: {Nimi}. Vastutav õpetaja: {VastutavÕpetaja.Nimi}.");
        }
    }
}
