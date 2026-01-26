using Stromnetz.Kraftwerke;
using System.Diagnostics;

namespace Stromnetz
{
    internal class Simulationsstatus
    {
        private readonly Kraftwerk[] Kraftwerke = [new Umweltschädlich("Kohle", 600, 0.9), new Umweltschädlich("Gas", 300, 0.4), new Umweltfreundlich("Atom", 800), new Umweltfreundlich("Wind", 400), new Umweltfreundlich("Solar", 200), new Umweltfreundlich("Wasser", 150)];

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
        public bool ShowInfo;
        public string[] Infos = [];

        private readonly Stopwatch stopwatch;
        private double letzteUpdateZeit = 0;
        private double letzteBedarfrechnungZeit = 0;
        private double letzteGraphZeit = 0;

        private readonly Random random = new();
        private double aktuellerBedarf = 1000.0;

        public Simulationsstatus()
        {
            stopwatch = new();
            stopwatch.Start();
        }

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
            kraftwerkPercentage[0] = kohle;
            kraftwerkPercentage[1] = gas;
            kraftwerkPercentage[2] = atom;
            kraftwerkPercentage[3] = wind;
            kraftwerkPercentage[4] = solar;
            kraftwerkPercentage[5] = wasser;
        }

        public void Update()
        {
            double gesamtProduktion = 0;
            double jetztEchtzeit = stopwatch.Elapsed.TotalSeconds;
            double deltaS = jetztEchtzeit - letzteUpdateZeit;
            letzteUpdateZeit = jetztEchtzeit;

            //Werte berrechnen
            if (jetztEchtzeit - letzteBedarfrechnungZeit >= SekProGraphpunkt)
            {
                aktuellerBedarf = random.Next(700, 1301);
                letzteBedarfrechnungZeit = jetztEchtzeit;
            }

            int index = 0;
            foreach (var k in Kraftwerke)
            {
                k.SetProduktion(kraftwerkPercentage[index]);
                gesamtProduktion += k.GetProduktion();
                index ++;
            } 

            // aktuelle werte anzeigen
            EnergieDiff = gesamtProduktion - aktuellerBedarf;
            CurrentCo2 = Kraftwerke[0].BerechneCo2() + Kraftwerke[1].BerechneCo2();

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
                SetGraphDaten(gesamtProduktion / 20.0);
                SetGraphMaxDaten(aktuellerBedarf / 20.0);

                letzteGraphZeit = jetztEchtzeit;

                if (GraphDaten.Count >= GraphPunkteMax)
                {
                    SimulationOver = true;
                    stopwatch.Stop();
                }
            }
        }

        private void GeneriereMonatsBuff()
        {
            string[] wetterOptionen = ["Sonnig", "Bewölkt", "Sturm", "Windstille", "Normal"];
            string aktuellesWetter = wetterOptionen[random.Next(wetterOptionen.Length)];

            foreach (var k in Kraftwerke)
            {
                k.WendeWetterEffektAn(aktuellesWetter);
            }

            Infos =
            [
                $"{aktuellesWetter.ToUpper()}",
                GetWetterBeschreibung(aktuellesWetter)
            ];

            ShowInfo = true;
        }

        private static string GetWetterBeschreibung(string wetter) => wetter switch
        {
            "Sonnig" => "Die Solarpanels laufen auf Hochtouren! (+50%)",
            "Windstille" => "Die Windräder stehen still. Ein schwerer Tag für das Netz.",
            "Sturm" => "Viel Windenergie, aber pass auf die Überlastung auf!",
            "Bewölkt" => "Wenig Ertrag aus Photovoltaik.",
            _ => "Ein ganz normaler Monat ohne besondere Vorkommnisse."
        };
    }
}