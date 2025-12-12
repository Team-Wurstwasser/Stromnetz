using System.Windows;
using System.Windows.Media;

namespace Stromnetz
{
    public partial class MainWindow : Window
    {
        private readonly Simulationsstatus simulationsStatus = new();

        public MainWindow()
        {
            InitializeComponent();
            Graphfeld.SizeChanged += Graphfeld_GrößeGeändert;
            simulationsStatus.SetGraphMaxDaten(100);
            simulationsStatus.SetGraphMaxDaten(80);
            simulationsStatus.SetGraphMaxDaten(70);
            simulationsStatus.SetGraphMaxDaten(60);
            simulationsStatus.SetGraphMaxDaten(50);
            simulationsStatus.SetGraphDaten(100);
            simulationsStatus.SetGraphDaten(80);
            simulationsStatus.SetGraphDaten(70);
            simulationsStatus.SetGraphDaten(60);
            simulationsStatus.SetGraphDaten(50);
        }

        private async Task SimulationsLoop()
        {
            ZeichneMaxGraph();
            ZeichneGraph();

            while (!simulationsStatus.SimulationOver)
            {
                await Task.Delay(100);
                ZeichneMaxGraph();
                ZeichneGraph();
            }
        }

        private void ZeichneMaxGraph()
        {
            int margin = 15;
            int schrittweite = 10;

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
                double x = i + 1 * schrittweite;
                double y = nutzbareHöhe * (1 - simulationsStatus.GraphMaxDaten[i] / MAX_WERT);

                LineSegment segment = new(new Point(x, y), isStroked: true);
                figurLinie.Segments.Add(segment);
            }

            graphLinie.Figures.Add(figurLinie);
            LinieMaxGraph.Data = graphLinie;
        }

        private void ZeichneGraph()
        {
            int margin = 15;
            int schrittweite = 10;

            double nutzbareHöhe = Graphfeld.ActualHeight - 2 * margin;
            const double MAX_WERT = Simulationsstatus.MAX_WERT;
            double startY = margin + nutzbareHöhe;

            if (simulationsStatus.GraphDaten.Count == 0)
            {
                GraphPath.Data = null;
                return;
            }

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