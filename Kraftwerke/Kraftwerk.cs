namespace Stromnetz.Kraftwerke
{
    internal abstract class Kraftwerk(string name, int maxProduktion)
    {
        protected double AktuelleProduktion;
        protected int MaxProduktion = maxProduktion;
        public string Name { get; } = name;

        protected double WetterEffekt = 1.0;

        public virtual double BerechneCo2() => 0;

        public abstract void WendeWetterEffektAn(string wetterTyp);

        public void SetProduktion(int sliderProzent)
        {
            AktuelleProduktion = (MaxProduktion * sliderProzent / 100.0) * WetterEffekt;
        }

        public double GetProduktion() => AktuelleProduktion;
    }
}
