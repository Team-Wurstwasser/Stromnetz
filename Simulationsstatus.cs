namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MAX_WERT = 100;

        public bool SimulationOver { get; private set; }

        public List<double> GraphDaten { get;} = [0];

        public void SetGraphDaten(double wert)
        {
            if (wert > MAX_WERT){wert = MAX_WERT;}
            if (wert < 0){wert = 0;}
            GraphDaten.Add(wert);
        }
    }
}
