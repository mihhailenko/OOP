



namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Isik inimene1 = new Isik();
            //inimene1.Nimi = "Mati";
            //inimene1.Sünniaasta = 2000;
            //inimene1.Tervita(); // Väljund: Tere! Mina olen Mati...

            List<ITööline> palgasaajad = new List<ITööline>();

            Õpetaja õpetaja1 = new Õpetaja();
            õpetaja1.Nimi = "Marina";
            õpetaja1.Sünniaasta = 1995;
            õpetaja1.Aine = "programmeerimine";
            õpetaja1.Tunnidkuus = 28;
            õpetaja1.Tunnitasu = 15;

            palgasaajad.Add(õpetaja1);

            Console.WriteLine("Väljamaksed:");
            foreach (ITööline isik in palgasaajad) {

                Isik inimene = (Isik)isik;

                Console.WriteLine($"{inimene.Nimi} saab palka: {isik.ArvutaPalk()}");
            }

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
