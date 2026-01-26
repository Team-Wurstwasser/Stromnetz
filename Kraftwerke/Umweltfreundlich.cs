namespace Stromnetz.Kraftwerke
{
    internal class Umweltfreundlich(string name, int max) : Kraftwerk(name, max)
    {
        public override double BerechneCo2() => 0;

        public override void WendeWetterEffektAn(string wetterTyp)
        {
            if (Name == "Solar")
            {
                WetterEffekt = wetterTyp == "Sonnig" ? 1.5 : (wetterTyp == "Bewölkt" ? 0.4 : 1.0);
            }
            else if (Name == "Windpark")
            {
                WetterEffekt = wetterTyp == "Sturm" ? 1.8 : (wetterTyp == "Windstille" ? 0.1 : 1.0);
            }
        }
    }
}