namespace Stromnetz.Kraftwerke
{
    internal class Umweltschädlich(string name, int max, double Co2ProMWh) : Kraftwerk(name, max)
    {
        private readonly double Co2ProMWh = Co2ProMWh;
        public override double BerechneCo2() => AktuelleProduktion * Co2ProMWh;
    }
}