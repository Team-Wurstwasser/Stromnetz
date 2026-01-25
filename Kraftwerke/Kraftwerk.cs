namespace Stromnetz.Kraftwerke
{
    internal abstract class Kraftwerk
    {
            public string Name { get; set; }
            public double MaxLeistung { get; set; }

            public Kraftwerk(string name, double maxLeistung)
            {
                Name = name;
                MaxLeistung = maxLeistung;
            }
    }
}
