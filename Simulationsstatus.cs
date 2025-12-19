namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MAX_WERT = 100;

        public bool SimulationOver { get; private set; }

        public List<double> GraphMaxDaten { get; } = [];
        public List<double> GraphDaten { get; } = [];

        public int[] KraftwerkPercentage { get; } = new int[6];

        public double CurrentCo2 { get; private set; }

        public double GesamtCo2 { get; private set; }

        public double GesamtZuwenigEnergie { get; private set; }

        public double GesamtZuvielEnergie { get; private set; }

        public double EnergieDiff { get; private set; }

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

        public void SetKraftwerkPercentage(int atom, int wind, int gas, int kohle, int solar, int wasser)
        {
            KraftwerkPercentage[0] = atom;
            KraftwerkPercentage[1] = wind;
            KraftwerkPercentage[2] = gas;
            KraftwerkPercentage[3] = kohle;
            KraftwerkPercentage[4] = solar;
            KraftwerkPercentage[5] = wasser;
        }

        public void Update()
        {

        }
    }
}