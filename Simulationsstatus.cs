using Stromnetz.Kraftwerke;
using System.Diagnostics;

namespace Stromnetz
{
    internal class Simulationsstatus
    {
        public const int MaxWert = 100;
        private const double SpieldauerSek = 300.0;
        private const int GraphPunkteMax = 10;
        private const double SekProGraphpunkt = 30;
        public bool SimulationOver { get; private set; }
        public List<double> GraphMaxDaten { get; } = [];
        public List<double> GraphDaten { get; } = [];
        private readonly int[] kraftwerkPercentage = new int[6];
        public double CurrentCo2 { get; private set; }
        public double GesamtCo2 { get; private set; }
        public double GesamtZuwenigEnergie { get; private set; }
        public double GesamtZuvielEnergie { get; private set; }
        public double EnergieDiff { get; private set; }
        public bool ShowInfo = true;
        public string[] Infos = [];

        private Stopwatch stopwatch = new Stopwatch();
        private double letzteUpdateZeit = 0;
        private double letzteBedarfrechnungZeit = 0;
        private double letzteGraphZeit = 0;

        private Random random = new Random();
        private double aktuellerBedarf = 1000.0;

        private Umweltschaedlich kohle = new Umweltschaedlich("Kohle", 600, 0.9);
        private Umweltschaedlich gas = new Umweltschaedlich("Gas", 300, 0.4);
        private Umweltfreundlich atom = new Umweltfreundlich("Atom", 800);
        private Umweltfreundlich wind = new Umweltfreundlich("Wind", 400);
        private Umweltfreundlich solar = new Umweltfreundlich("Solar", 200);
        private Umweltfreundlich wasser = new Umweltfreundlich("Wasser", 150);

        public void SetGraphMaxDaten(double wert)
        {
            if (wert > MaxWert) { wert = MaxWert; }
            if (wert < 0) { wert = 0; }
            GraphMaxDaten.Add(wert);
        }

        public void SetGraphDaten(double wert)
        {
            if (wert > MaxWert) { wert = MaxWert; }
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

        public void StartSimulation()
        {
            stopwatch.Restart();
            letzteUpdateZeit = 0;
            letzteBedarfrechnungZeit = 0;
            SimulationOver = false;
        }

        public void Update()
        {
            if (letzteUpdateZeit == 0) StartSimulation();
            if (SimulationOver) return;

            double jetztEchtzeit = stopwatch.Elapsed.TotalSeconds;
            double deltaS = jetztEchtzeit - letzteUpdateZeit;
            letzteUpdateZeit = jetztEchtzeit;

            // bedarf
            if (jetztEchtzeit - letzteBedarfrechnungZeit >= SekProGraphpunkt)
            {
                aktuellerBedarf = random.Next(700, 1301);
                letzteBedarfrechnungZeit = jetztEchtzeit;
            }

            // produktion berechnen
            double prodAtom = atom.MaxLeistung * (kraftwerkPercentage[0] / 100.0);
            double prodWind = wind.MaxLeistung * (kraftwerkPercentage[1] / 100.0);
            double prodGas = gas.MaxLeistung * (kraftwerkPercentage[2] / 100.0);
            double prodKohle = kohle.MaxLeistung * (kraftwerkPercentage[3] / 100.0);
            double prodSolar = solar.MaxLeistung * (kraftwerkPercentage[4] / 100.0);
            double prodWasser = wasser.MaxLeistung * (kraftwerkPercentage[5] / 100.0);

            double gesamtProduktion = prodAtom + prodWind + prodGas + prodKohle + prodSolar + prodWasser;

            // aktuelle werte anzeigen
            EnergieDiff = gesamtProduktion - aktuellerBedarf;
            CurrentCo2 = (prodKohle * kohle.Co2ProMWh) + (prodGas * gas.Co2ProMWh);

            // energie defizit überschuss
            double zeitFaktorStunden = deltaS / 3600.0;
            double momentaneEnergieMenge = EnergieDiff * zeitFaktorStunden;

            if (momentaneEnergieMenge > 0)
            {
                if (GesamtZuwenigEnergie > 0)
                {
                    double abtrag = Math.Min(momentaneEnergieMenge, GesamtZuwenigEnergie);
                    GesamtZuwenigEnergie -= abtrag;
                    momentaneEnergieMenge -= abtrag;
                }
                GesamtZuvielEnergie += momentaneEnergieMenge;
            }
            else if (momentaneEnergieMenge < 0)
            {
                double mangelBetrag = Math.Abs(momentaneEnergieMenge);

                if (GesamtZuvielEnergie > 0)
                {
                    double abtrag = Math.Min(mangelBetrag, GesamtZuvielEnergie);
                    GesamtZuvielEnergie -= abtrag;
                    mangelBetrag -= abtrag;
                }
                GesamtZuwenigEnergie += mangelBetrag;
            }

            if (jetztEchtzeit - letzteGraphZeit >= SekProGraphpunkt)
            {
                SetGraphDaten(CurrentCo2 / 10.0);
                SetGraphMaxDaten(aktuellerBedarf / 20.0);

                letzteGraphZeit = jetztEchtzeit;

                if (GraphDaten.Count >= GraphPunkteMax)
                {
                    SimulationOver = true;
                    stopwatch.Stop();
                }
            }
        }
    }
}