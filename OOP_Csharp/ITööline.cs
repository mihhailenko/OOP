using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    public enum TööTüüp
    {
        Palk,
        Toetus
    }

    public interface ITööline
    {
        TööTüüp VäljamakseTüüp { get; set; } // Töö tüübi omadus
        double ArvutaPalk(); // Meetod, mis arvutab tööline palga


    }
}
