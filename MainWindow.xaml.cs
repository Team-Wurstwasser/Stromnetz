using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Stromnetz
{
    public partial class MainWindow : Window
    {
        private readonly Simulationsstatus simulationsStatus = new();

        public MainWindow()
        {
            InitializeComponent();
            Graphfeld.SizeChanged += Graphfeld_GrößeGeändert;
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
            if (simulationsStatus.GraphDaten.Count < 2)
            {
                LinieGraph.Data = null;
                return;
            }
            
            PathFigure figure = new();

            PathGeometry graphLinie = new();
            graphLinie.Figures.Add(figure);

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