namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MAX_WERT = 100;

        public bool SimulationOver { get; private set; }

        public List<double> GraphMaxDaten { get; } = [];
        public List<double> GraphDaten { get; } = [];

        public double[] Kraftwerk_percentage { get; set; } = [6];

        public double Current_Co2 { get; }

        public double Gesamt_Co2 { get; }

        public double ZuwenigEnegie { get; }

        public double ZuvielEnergie { get; }

        public void SetGraphMaxDaten(double wert)
        {
            if (wert > MAX_WERT){wert = MAX_WERT;}
            if (wert < 0){wert = 0;}
            GraphMaxDaten.Add(wert);
        }

        public void SetGraphDaten(double wert)
        {
            if (wert > MAX_WERT) { wert = MAX_WERT; }
            if (wert < 0) { wert = 0; }
            GraphDaten.Add(wert);
        }
    }
}