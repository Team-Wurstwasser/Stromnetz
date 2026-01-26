using Stromnetz.Kraftwerke;
using System.Diagnostics;
using System.Threading;

namespace Stromnetz
{
    internal class Simulationsstatus
    {
        private readonly Kraftwerk[] Kraftwerke = [new Umweltschädlich("Kohle", 600, 0.9), new Umweltschädlich("Gas", 300, 0.4), new Umweltfreundlich("Atom", 800), new Umweltfreundlich("Wind", 400), new Umweltfreundlich("Solar", 200), new Umweltfreundlich("Wasser", 150)];

        public const int MaxWert = 100;
        const int Teiler = 13;
        public const int GraphPunkteMax = 120;
        private const double SekProGraphpunkt = 5;
        private const double SekProMonat = SekProGraphpunkt * GraphPunkteMax / 12;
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
        private double aktuellerBedarf;

        public Simulationsstatus()
        {
            stopwatch = new();
            stopwatch.Start();
            GeneriereMaxDaten();
            aktuellerBedarf = GraphMaxDaten[0] * Teiler;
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
            if (jetztEchtzeit - letzteBedarfrechnungZeit >= SekProMonat)
            {
                GeneriereMonatsBuff();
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

            // energie defizit überschuss gesamt
            double zeitFaktorStunden = deltaS / 3600.0;

            if (EnergieDiff > 0)
            {
                GesamtZuvielEnergie += EnergieDiff * zeitFaktorStunden;
            }
            else if (EnergieDiff < 0)
            {
                GesamtZuwenigEnergie += Math.Abs(EnergieDiff) * zeitFaktorStunden;
            }

            // co2 gesamt
            GesamtCo2 += CurrentCo2 * zeitFaktorStunden;

            //graph
            if (jetztEchtzeit - letzteGraphZeit >= SekProGraphpunkt)
            {
                SetGraphDaten(gesamtProduktion / Teiler);

                if (GraphDaten.Count - 1 < GraphMaxDaten.Count)
                {
                    aktuellerBedarf = GraphMaxDaten[GraphDaten.Count - 1] * Teiler;
                }

                letzteGraphZeit = jetztEchtzeit;
            }
        }

        private void GeneriereMonatsBuff()
        {
            string[] wetterOptionen = ["Sonnig", "Windstille", "Sturm", "Bewölkt", "Streik", "Sicherheitsüberprüfung", "Sahara-Staub", "Rekord-Schmelze", "Politische Krise", "Kühlwassermangel", "Eisansatz", "Algenblüte", "Panel-Reinigung", "Hackerangrif", "Pipeline - Leck", "Normal"];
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

            GeneriereMaxDaten();

            if (GraphMaxDaten.Count >= GraphPunkteMax)
            {
                SimulationOver = true;
                stopwatch.Stop();
            }
            else
            {
                ShowInfo = true;
            }
        }

        private void GeneriereMaxDaten()
        {
            for (int i = 1; i <= 10; i++)
            {
                SetGraphMaxDaten((random.Next(700, 1300) + random.NextDouble()) / Teiler);
            }
        }

        private static string GetWetterBeschreibung(string wetter) => wetter switch
        {
            "Sonnig" => "Die Solarpanels laufen auf Hochtouren! (150%)",
            "Windstille" => "Die Windräder stehen still. Ein schwerer Tag für das Netz.",
            "Sturm" => "Viel Windenergie, aber pass auf die Überlastung auf!",
            "Bewölkt" => "Wenig Ertrag aus Photovoltaik.",
            "Streik" => "Streik im Kohlebergbau! Die Kohlezufuhr bricht ein. (30%)",
            "Sicherheitsüberprüfung" => "Riss im Reaktor gefunden! Atomkraftwerk wurde sofort abgeschaltet. (0%)",
            "Sahara-Staub" => "Sahara-Staub hüllt das Land ein. Die Solarpanels sind völlig verschmutzt. (10%)",
            "Rekord-Schmelze" => "Rekord-Schmelze! Die Stauseen laufen über, maximale Energie aus Wasserkraft. (200%)",
            "Politische Krise" => "Gas-Importe gestoppt! Die Reserven müssen streng rationiert werden. (25%)",
            "Kühlwassermangel" => "Hitzewelle: Flüsse zu warm. Thermische Kraftwerke müssen drosseln. (65%)",
            "Eisansatz" => "Eisansatz an Rotorblättern! Windräder müssen aus Sicherheitsgründen fast stoppen. (20%)",
            "Algenblüte" => "Massive Algenblüte! Die Einlassgitter der Wasserkraftwerke sind verstopft. (65%)",
            "Panel-Reinigung" => "Frühlingsputz! Die Solarpanels wurden professionell gereinigt. (130%)",
            "Hackerangriff" => "Großteilige Hackerangriffe auf das Stromnetz! Kraftwerke laufen im Notbetrieb. (35%)",
            "Pipeline-Leck" => "Technischer Defekt: Gas-Pipeline-Leck! Die Kapazität ist halbiert. (50%)",
            _ => "Ein ganz normaler Monat ohne besondere Vorkommnisse."
        };
    }
}