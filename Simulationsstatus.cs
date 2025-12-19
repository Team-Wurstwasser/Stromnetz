namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MAX_WERT = 100;

        public bool SimulationOver { get; private set; }

        public List<double> GraphMaxDaten { get; } = [];
        public List<double> GraphDaten { get; } = [];

        public int[] Kraftwerk_Percentage { get; } = new int[6];

        public double Current_Co2 { get; private set; }

        public double Gesamt_Co2 { get; private set; }

        public double ZuwenigEnegie { get; private set; }

        public double ZuvielEnergie { get; private set; }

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
            Kraftwerk_Percentage[0] = atom;
            Kraftwerk_Percentage[1] = wind;
            Kraftwerk_Percentage[2] = gas;
            Kraftwerk_Percentage[3] = kohle;
            Kraftwerk_Percentage[4] = solar;
            Kraftwerk_Percentage[5] = wasser;
        }

        public void Update()
        {

        }
    }
}