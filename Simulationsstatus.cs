namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public bool SimulationOver { get; private set; }

        public List<double> GraphDaten { get; private set; } = [];
    }
}
