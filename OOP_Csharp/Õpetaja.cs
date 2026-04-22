using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    public class Õpetaja : Isik, ITööline
    {
        public double Tunnitasu { get; set; }
        public int Tunnidkuus { get; set; }

        public string Aine { get; set; }

        public TööTüüp VäljamakseTüüp { get; set; } = TööTüüp.Palk;

        public Õpetaja() : base("")
        {
        }
        public Õpetaja(string nimi, string aine, double tunnitasu) : base(nimi)
        {
            Nimi = nimi;
            Aine = aine;
            Tunnitasu = tunnitasu;
        }


        public virtual double ArvutaPalk()
        {
            return Tunnitasu * Tunnidkuus;
        }

        public override string Kirjelda()
        {
            return $"Mina olen õpetaja {Nimi} ja ma õpetan: {Aine}.";
        }
        public void Õpeta()
        { 
            Console.WriteLine($"{Nimi} õpetab ainet: {Aine}.");
        }


    }
}
