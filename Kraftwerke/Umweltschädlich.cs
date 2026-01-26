namespace Stromnetz.Kraftwerke
{
    internal class Umweltschädlich(string name, int max, double Co2ProMWh) : Kraftwerk(name, max)
    {
        private readonly double Co2ProMWh = Co2ProMWh;
        public override double BerechneCo2() => AktuelleProduktion * Co2ProMWh;

        public override void WendeWetterEffektAn(string wetterTyp)
        {
            WetterEffekt = 1.0;

            if (wetterTyp == "Hackerangriff")
            {
                WetterEffekt = 0.45;
                return;
            }

            if (wetterTyp == "Kühlwassermangel")
            {
                WetterEffekt = 0.65;
                return;
            }

            switch (Name)
            {
                case "Atom":
                    WetterEffekt = wetterTyp switch
                    {
                        "Sicherheitsüberprüfung" => 0.0,
                        _ => 1.0
                    };
                    break;

                case "Kohle":
                    WetterEffekt = wetterTyp switch
                    {
                        "Streik" => 0.3,
                        _ => 1.0
                    };
                    break;

                case "Gas":
                    WetterEffekt = wetterTyp switch
                    {
                        "Politische Krise" => 0.25,
                        "Pipeline-Leck" => 0.5,
                        _ => 1.0
                    };
                    break;
            }
        }
    }
}