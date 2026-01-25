using System;
using System.Collections.Generic;
using System.Text;

namespace Stromnetz.Kraftwerke
{
    internal class Umweltschaedlich : Kraftwerk
    {
        public double Co2ProMWh { get; set; } // Tonnen CO2 pro erzeugter Megawattstunde

        public Umweltschaedlich(string name, double maxLeistung, double co2)
            : base(name, maxLeistung)
        {
            Co2ProMWh = co2;
        }

        // Standard-Konstruktor für die Initialisierung in der Status-Klasse
        public Umweltschaedlich() : base("Unbekannt", 0) { }
    }
}
