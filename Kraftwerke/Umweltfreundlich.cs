using System;
using System.Collections.Generic;
using System.Text;

namespace Stromnetz.Kraftwerke
{
    internal class Umweltfreundlich : Kraftwerk
    {
        public Umweltfreundlich(string name, double maxLeistung)
        : base(name, maxLeistung) { }

        public Umweltfreundlich() : base("Unbekannt", 0) { }
    }
}
