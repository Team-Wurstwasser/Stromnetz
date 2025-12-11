using System.Windows;

namespace Stromnetz
{
    public partial class MainWindow : Window
    {
        private readonly Simulationsstatus simulationsStatus = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async Task SimulationsLoop()
        {
            while (!simulationsStatus.SimulationOver)
            {
                await Task.Delay(100);
            }
        }

        private async void Landschaftsfeld_Loaded(object sender, RoutedEventArgs e)
        {
            await SimulationsLoop();
        }
    }
}