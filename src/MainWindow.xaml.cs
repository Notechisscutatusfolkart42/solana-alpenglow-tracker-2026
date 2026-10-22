using System;
using System.Globalization;
using System.Windows;
using System.Windows.Interop;

namespace SolanaAlpenglowTracker
{
    /// <summary>
    /// Main window for Solana Alpenglow Tracker.
    /// Handles UI events, RPC client integration, and dashboard updates.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RpcClient _rpcClient = new RpcClient();
        private readonly PerformanceMonitor _performanceMonitor = new PerformanceMonitor();
        private readonly Settings _settings = Settings.Load();

        public MainWindow()
        {
            InitializeComponent();
            UpdateStatus("Ready");
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            btnRefresh.IsEnabled = false;
            UpdateStatus("Fetching data from RPC...");

            try
            {
                var snapshot = await _performanceMonitor.EstimateFinalityAsync();

                txtFinalityMs.Text = $"{snapshot.FinalityMs:F0} ms";
                txtTps.Text = snapshot.Tps.ToString("F0", CultureInfo.InvariantCulture);
                txtSlot.Text = snapshot.Slot.ToString(CultureInfo.InvariantCulture);

                var health = await _rpcClient.GetHealthAsync();
                txtHealth.Text = string.IsNullOrEmpty(health) ? "unknown" : health;

                var slot = await _rpcClient.GetSlotAsync();
                if (slot.HasValue)
                {
                    txtSlot.Text = slot.Value.ToString(CultureInfo.InvariantCulture);
                }

                UpdateHistoryList();
                UpdateStatus("Data updated");
            }
            catch (Exception)
            {
                UpdateStatus("Error fetching data");
            }
            finally
            {
                btnRefresh.IsEnabled = true;
            }
        }

        private void UpdateHistoryList()
        {
            lstHistory.Items.Clear();
            foreach (var snapshot in _performanceMonitor.History)
            {
                lstHistory.Items.Add(
                    $"{snapshot.Timestamp:HH:mm:ss} — {snapshot.FinalityMs:F0} ms — TPS {snapshot.Tps:F0} — Slot {snapshot.Slot}");
            }
        }

        private void UpdateStatus(string message)
        {
            txtStatus.Text = message;
        }

        protected override void OnClosed(EventArgs e)
        {
            _rpcClient?.Dispose();
            base.OnClosed(e);
        }
    }
}