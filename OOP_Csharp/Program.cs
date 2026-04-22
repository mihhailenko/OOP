


using System;
using System.Collections.Generic;

namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<ITööline> palgasaajad = new List<ITööline>();

            Õpetaja Marina = new Õpetaja();
            Marina.Nimi = "Marina";
            Marina.Sünniaasta = 1995;
            Marina.Aine = "programmeerimine";
            Marina.Tunnidkuus = 28;
            Marina.Tunnitasu = 50;
            
            Õpetaja Jüri = new Õpetaja { Nimi = "Jüri", Sünniaasta = 1980, Aine = "Programmeerimise alused", Tunnidkuus = 40, Tunnitasu = 40 };

            Õpilane Artjom = new Õpilane();
            Artjom.Nimi = "Artjom";
            Artjom.Sünniaasta = 2008;
            Artjom.Puudumised = 7;
            Artjom.KeskmineHinne = 4.67;
            Artjom.Klass = 10;

            Õpilane Kati = new Õpilane { Nimi = "Dominic", Sünniaasta = 2009, Puudumised = 120, Klass=9, KeskmineHinne = 2, SaabEritoetust = false };
            Õpilane olga = new Õpilane("Olga", "TTHK", 5);
            Õpetaja Mari = new Õpetaja("Mari", "Sotsiaalained", 40);


            // Lisame kõik palgasaajad ühte listi

            palgasaajad.AddRange(new ITööline[] { Artjom, Marina, Kati, Jüri, olga, Mari});


            // 2. variant täitmine tsükli abil
            Random rnd = new Random();
            string[] nimed = { "Maria", "Kati", "Juhan", "Anna", "Siim" };

            for (int i = 0; i < nimed.Length; i++)
            {
                Õpilane õpilane = new Õpilane
                {
                    // see oli õpetaja vastus aga see võib tekkida kordav andmeid ehk inimesel võivad need dubleerida
                    //Nimi = nimed[rnd.Next(nimed.Length)],
                    Nimi = nimed[i],
                    Klass = rnd.Next(1, 13),
                    Sünniaasta = rnd.Next(2007, 2010),
                    Kool = "TTHK",
                    KeskmineHinne = rnd.NextDouble() * 5,
                    Puudumised = rnd.Next(0, 350),
                    SaabEritoetust = rnd.Next(0, 2) == 1,
                    Staatus = (Õppevorm)rnd.Next(0, 4)


                };
                palgasaajad.Add(õpilane);
            }

            Console.WriteLine("\n--- Õpilase andmed ---");
            foreach (Isik isik in palgasaajad)
            {
                isik.Tervita();
            }

            Console.WriteLine("Väljamaksed:");
            foreach (ITööline isik in palgasaajad) {

                Isik inimene = (Isik)isik;

                string tüüp = isik.VäljamakseTüüp.ToString().ToLower();
                Console.WriteLine($"{inimene.GetType().Name} {inimene.Nimi} saab {tüüp}: {isik.ArvutaPalk()}");
            }



            Direktor direktor = new Direktor
            {
                Nimi = "Paul",
                Aine = "juhtimine",
                Tunnitasu = 60,
                Tunnidkuus = 20,
                Lisatasu = 500
            };
            palgasaajad.Add(direktor);

            Koolihaldus minuKool = new Koolihaldus();

            foreach (Isik isik in palgasaajad)
            {
                minuKool.LisaInimene(isik);
            }

            minuKool.KuvaKõik();


            minuKool.Otsi("Paul");
            minuKool.Otsi(2008);


            Console.WriteLine($"Kokku on {Isik.InimesteKoguarv} isikut");

            minuKool.SalvestaFaili("test.txt");

            //õpetaja1.Kirjelda();
            //õpetaja1.Õpeta();

            //Õpilane õpilane1 = new Õpilane();
            //õpilane1.Nimi = "Artjom";
            //õpilane1.Sünniaasta = 2008;

            //õpilane1.Kool = "Tallinna Tööstushariduskeskus";
            //õpilane1.Klass = 1;
            //õpilane1.Kirjelda();
            //õpilane1.Õpi();
        }
    }    
}
