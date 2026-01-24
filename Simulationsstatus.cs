using Stromnetz.Kraftwerke;

namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MAX_WERT = 100;

        public bool SimulationOver { get; private set; }

        public List<double> GraphMaxDaten { get; } = [];
        public List<double> GraphDaten { get; } = [];

        private readonly int[] kraftwerkPercentage = new int[6];

        public double CurrentCo2 { get; private set; }

        public double GesamtCo2 { get; private set; }

        public double GesamtZuwenigEnergie { get; private set; }

        public double GesamtZuvielEnergie { get; private set; }

        public double EnergieDiff { get; private set; }

        private readonly Umweltschädlich kohle = new();
        private readonly Umweltschädlich gas = new();
        private readonly Umweltfreundlich atom = new();
        private readonly Umweltfreundlich wind = new();
        private readonly Umweltfreundlich solar = new();
        private readonly Umweltfreundlich wasser = new();

        public bool ShowInfo = true;

        public string[] Infos = [];

        public void SetGraphMaxDaten(double wert)
        {
            if (wert > MAX_WERT) { wert = MAX_WERT; }
            if (wert < 0) { wert = 0; }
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
            kraftwerkPercentage[0] = atom;
            kraftwerkPercentage[1] = wind;
            kraftwerkPercentage[2] = gas;
            kraftwerkPercentage[3] = kohle;
            kraftwerkPercentage[4] = solar;
            kraftwerkPercentage[5] = wasser;
        }

        public void Update()
        {

        }
    }
}