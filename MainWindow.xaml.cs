using System.Security.AccessControl;
using System.Windows;
using System.Windows.Media;

namespace Stromnetz
{
    public partial class MainWindow : Window
    {
        private Simulationsstatus simulationsStatus = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async Task SimulationsLoop()
        {
            Zeichne();

            while (!simulationsStatus.SimulationOver)
            {
                await Task.Delay(100);
                if (simulationsStatus.ShowInfo)
                {
                    Info.Visibility = Visibility.Visible;
                    Balance_Info.Text = string.Join(Environment.NewLine, simulationsStatus.Infos);
                }
                else
                {
                    Zeichne();
                    simulationsStatus.Update();
                }
            }

            UpdateSimulationOverMenu();
            SetUiState(false);
        }

        private void Zeichne()
        {
            ZeichneMaxGraph();
            ZeichneGraph();
            UpdateSeitenLeiste();
        }

        private void ZeichneMaxGraph()
        {
            const int margin = 15;
            const int maxSchritte = Simulationsstatus.GraphPunkteMax;
            double schrittweite = Graphfeld.ActualWidth / maxSchritte;

            double nutzbareHöhe = Graphfeld.ActualHeight - 2 * margin;
            const double MAX_WERT = Simulationsstatus.MaxWert;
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

            for (int i = 0; i < Math.Min(simulationsStatus.GraphMaxDaten.Count, maxSchritte); i++)
            {
                double x = (i + 1) * schrittweite;
                double y = margin + nutzbareHöhe * (1 - simulationsStatus.GraphMaxDaten[i] / MAX_WERT);

                LineSegment segmentLinie = new(new Point(x, y), isStroked: true);
                figurLinie.Segments.Add(segmentLinie);
            }

            graphLinie.Figures.Add(figurLinie);
            LinieMaxGraph.Data = graphLinie;
        }

        private void ZeichneGraph()
        {
            const int margin = 15;
            const int maxSchritte = Simulationsstatus.GraphPunkteMax;
            double schrittweite = Graphfeld.ActualWidth / maxSchritte;

            double nutzbareHöhe = Graphfeld.ActualHeight - 2 * margin;
            const double MAX_WERT = Simulationsstatus.MaxWert;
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

            figurPath.Segments.Add(new LineSegment(new Point(0, startY), isStroked: true));

            double letzterX = 0;

            for (int i = 0; i < Math.Min(simulationsStatus.GraphDaten.Count, maxSchritte); i++)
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

        private void UpdateSeitenLeiste()
        {
            CurrentCo2.Text = $"{simulationsStatus.CurrentCo2:F2} kg";
            GesamtCo2.Text = $"{simulationsStatus.GesamtCo2:F2} kg";
            GesamtZuwenig.Text = $"{simulationsStatus.GesamtZuwenigEnergie:F2} MWh";
            GesamtZuviel.Text = $"{simulationsStatus.GesamtZuvielEnergie:F2} MWh";

            if (simulationsStatus.EnergieDiff > 0)
            {
                EnergieStatus.Text = $"+{simulationsStatus.EnergieDiff:F2} MWh";
            }
            else if (simulationsStatus.EnergieDiff < 0)
            {
                EnergieStatus.Text = $"{simulationsStatus.EnergieDiff:F2} MWh";
            }
            else
            {
                EnergieStatus.Text = "0.00 MWh";
            }
        }

        private void UpdateSimulationOverMenu()
        {
            OverGesamtCo2.Text = $"{simulationsStatus.GesamtCo2:F2} kg";
            OverGesamtZuwenig.Text = $"{simulationsStatus.GesamtZuwenigEnergie:F2} MWh";
            OverGesamtZuviel.Text = $"{simulationsStatus.GesamtZuvielEnergie:F2} MWh";
        }

        private void SetUiState(bool isSimulationRunning)
        {
            SimulationOverMenu.Visibility = isSimulationRunning ? Visibility.Hidden : Visibility.Visible;
            Simulationsebene.Visibility = isSimulationRunning ? Visibility.Visible : Visibility.Hidden;

            SimulationStartMenu.Visibility = Visibility.Hidden;
        }

        private void Slider_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (Atom == null || Wind == null || Gas == null || Kohle == null || Solar == null || Wasser == null)
            { 
                return; 
            }
            else 
            {
                simulationsStatus.SetKraftwerkPercentage((int)Atom.Value, (int)Wind.Value, (int)Gas.Value, (int)Kohle.Value, (int)Solar.Value, (int)Wasser.Value);
            }
        }

        private async void Start_Click(object sender, RoutedEventArgs e)
        {
            simulationsStatus = new();

            SetUiState(true);
            await SimulationsLoop();
        }

        private async void StartAgain_Click(object sender, RoutedEventArgs e)
        {
            simulationsStatus = new();

            SetUiState(true);
            await SimulationsLoop();
        }

        private void Close_Info_Click(object sender, RoutedEventArgs e)
        {
            Info.Visibility = Visibility.Hidden;
            simulationsStatus.ShowInfo = false;
        }
    }
}