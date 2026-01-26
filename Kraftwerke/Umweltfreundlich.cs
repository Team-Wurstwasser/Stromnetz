namespace Stromnetz.Kraftwerke
{
    internal class Umweltfreundlich(string name, int max) : Kraftwerk(name, max)
    {
        public override double BerechneCo2() => 0;

        public override void WendeWetterEffektAn(string wetterTyp)
        {
            WetterEffekt = 1.0;

            if (wetterTyp == "Hackerangriff")
            {
                WetterEffekt = 0.45;
                return;
            }

            switch (Name)
            {
                case "Atom":
                    WetterEffekt = wetterTyp switch
                    {
                        "Sicherheitsüberprüfung" => 0.0,
                        "Kühlwassermangel" => 0.65,
                        _ => 1.0
                    };
                    break;

                case "Solar":
                    WetterEffekt = wetterTyp switch
                    {
                        "Sonnig" => 1.5,
                        "Bewölkt" => 0.4,
                        "Sahara-Staub" => 0.1,
                        "Panel-Reinigung" => 1.3,
                        _ => 1.0
                    };
                    break;

                case "Wind":
                    WetterEffekt = wetterTyp switch
                    {
                        "Sturm" => 1.8,
                        "Windstille" => 0.0,
                        "Eisansatz" => 0.2,
                        _ => 1.0
                    };
                    break;

                case "Wasser":
                    WetterEffekt = wetterTyp switch
                    {
                        "Rekord-Schmelze" => 2.0,
                        "Algenblüte" => 0.75,
                        _ => 1.0
                    };
                    break;
            }
        }
    }
}