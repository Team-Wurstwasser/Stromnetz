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
            simulationsStatus.SetGraphDaten(100);
            simulationsStatus.SetGraphDaten(80);
            simulationsStatus.SetGraphDaten(70);
            simulationsStatus.SetGraphDaten(60);
            simulationsStatus.SetGraphDaten(50);
        }

        private async Task SimulationsLoop()
        {
            while (!simulationsStatus.SimulationOver)
            {
                ZeichneGraph();
                await Task.Delay(100);
            }
        }

        private void ZeichneGraph()
        {
            double maxHoehe = Graphfeld.ActualHeight;

            const double MAX_WERT = Simulationsstatus.MAX_WERT;

            if (simulationsStatus.GraphDaten.Count < 2)
            {
                LinieGraph.Data = null;
                return;
            }

            PathGeometry graphLinie = new();
            PathFigure figurLinie = new();

            double startY = maxHoehe * (1 - simulationsStatus.GraphDaten[0] / MAX_WERT);

            figurLinie.StartPoint = new Point(0, startY);

            for (int i = 1; i < simulationsStatus.GraphDaten.Count; i++)
            {
                double x = i * 10;
                double y = maxHoehe * (1 - simulationsStatus.GraphDaten[i] / MAX_WERT);

                LineSegment segment = new(new Point(x, y), isStroked: true);
                figurLinie.Segments.Add(segment);
            }

            graphLinie.Figures.Add(figurLinie);
            LinieGraph.Data = graphLinie;
        }

        private async void Landschaftsfeld_Loaded(object sender, RoutedEventArgs e)
        {
            await SimulationsLoop();
        }

        private void Graphfeld_GrößeGeändert(object sender, SizeChangedEventArgs e)
        {
            ZeichneGraph();
        }
    }
}