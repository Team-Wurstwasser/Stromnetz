using System.Windows;
using System.Windows.Media;

namespace Stromnetz
{
    public partial class MainWindow : Window
    {
        private readonly Simulationsstatus simulationsStatus = new();
        readonly Random random = new();

        public MainWindow()
        {
            InitializeComponent();
            Graphfeld.SizeChanged += Graphfeld_GrößeGeändert;
        }

        private async Task SimulationsLoop()
        {
            ZeichneMaxGraph();
            ZeichneGraph();

            while (!simulationsStatus.SimulationOver)
            {
                await Task.Delay(1000);
                ZeichneMaxGraph();
                ZeichneGraph();
            }
        }

        private void ZeichneMaxGraph()
        {
            const int margin = 15;
            double schrittweite = Graphfeld.ActualWidth / 100;

            double nutzbareHöhe = Graphfeld.ActualHeight - 2 * margin;
            const double MAX_WERT = Simulationsstatus.MAX_WERT;
            double startY = margin + nutzbareHöhe;

            if (simulationsStatus.GraphMaxDaten.Count == 0)
            {
                LinieMaxGraph.Data = null;
                return;
            }

            PathGeometry graphLinie = new();
            PathFigure figurLinie = new()
            {
                StartPoint = new Point(0, startY)
            };

            for (int i = 1; i < simulationsStatus.GraphMaxDaten.Count; i++)
            {
                double x = (i + 1) * schrittweite;
                double y = margin + nutzbareHöhe * (1 - simulationsStatus.GraphMaxDaten[i] / MAX_WERT);

                LineSegment segment = new(new Point(x, y), isStroked: true);
                figurLinie.Segments.Add(segment);
            }

            graphLinie.Figures.Add(figurLinie);
            LinieMaxGraph.Data = graphLinie;
        }

        private void ZeichneGraph()
        {
            const int margin = 15;
            double schrittweite = Graphfeld.ActualWidth / 100;

            double nutzbareHöhe = Graphfeld.ActualHeight - 2 * margin;
            const double MAX_WERT = Simulationsstatus.MAX_WERT;
            double bodenY = Graphfeld.ActualHeight;
            double startY = margin + nutzbareHöhe;

            if (simulationsStatus.GraphDaten.Count == 0)
            {
                LinieGraph.Data = null;
                GraphPath.Data = null;
                return;
            }

            PathGeometry graphLinie = new();
            PathGeometry graphPath = new();

            PathFigure figurLinie = new()
            {
                StartPoint = new Point(0, startY)
            };

            PathFigure figurPath = new()
            {
                StartPoint = new Point(0, bodenY),
                IsClosed = true
            };

            double letzterX = 0;

            for (int i = 0; i < simulationsStatus.GraphDaten.Count; i++)
            {
                double x = (i + 1) * schrittweite;
                double y = margin + nutzbareHöhe * (1 - simulationsStatus.GraphDaten[i] / MAX_WERT);

                letzterX = x;

                Point aktuellerPunkt = new(x, y);

                LineSegment segmentLinie = new(aktuellerPunkt, isStroked: true);
                LineSegment segmentPath = new(aktuellerPunkt, isStroked: true);

                figurLinie.Segments.Add(segmentLinie);
                figurPath.Segments.Add(segmentPath);
            }

            figurPath.Segments.Add(new LineSegment(new Point(letzterX, bodenY), isStroked: true));

            graphLinie.Figures.Add(figurLinie);
            graphPath.Figures.Add(figurPath);

            LinieGraph.Data = graphLinie;
            GraphPath.Data = graphPath;
        }

        private async void Landschaftsfeld_Loaded(object sender, RoutedEventArgs e)
        {
            await SimulationsLoop();
        }

        private void Graphfeld_GrößeGeändert(object sender, SizeChangedEventArgs e)
        {
            ZeichneMaxGraph();
        }
    }
}