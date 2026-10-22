using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SolanaAlpenglowTracker
{
    /// <summary>
    /// Represents a single finality measurement snapshot.
    /// </summary>
    public class FinalitySnapshot
    {
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public double FinalityMs { get; set; }
        public double Tps { get; set; }
        public ulong Slot { get; set; }
    }

    /// <summary>
    /// Monitors Solana network performance and estimates finalization time.
    /// </summary>
    public class PerformanceMonitor
    {
        private readonly List<FinalitySnapshot> _history = new List<FinalitySnapshot>();
        private readonly int _maxHistorySize = 1000;

        /// <summary>
        /// Gets the read-only history of finality snapshots.
        /// </summary>
        public IReadOnlyList<FinalitySnapshot> History => _history.AsReadOnly();

        /// <summary>
        /// Estimates finality time from current performance samples.
        /// TODO: implement actual calculation from performance samples.
        /// </summary>
        public async Task<FinalitySnapshot> EstimateFinalityAsync()
        {
            // TODO: implement actual calculation from performance samples
            var snapshot = new FinalitySnapshot
            {
                Timestamp = DateTime.UtcNow,
                FinalityMs = 6600,
                Tps = 4721,
                Slot = 0
            };

            _history.Add(snapshot);
            if (_history.Count > _maxHistorySize)
            {
                _history.RemoveAt(0);
            }

            return snapshot;
        }

        /// <summary>
        /// Adds a manual snapshot to history.
        /// </summary>
        public void AddSnapshot(FinalitySnapshot snapshot)
        {
            _history.Add(snapshot);
            if (_history.Count > _maxHistorySize)
            {
                _history.RemoveAt(0);
            }
        }

        /// <summary>
        /// Clears all history.
        /// </summary>
        public void ClearHistory()
        {
            _history.Clear();
        }
    }
}