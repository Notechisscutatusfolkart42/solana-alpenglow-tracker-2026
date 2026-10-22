using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SolanaAlpenglowTracker
{
    /// <summary>
    /// Client for Solana JSON-RPC API.
    /// Provides methods to query network health, slot, epoch info, performance samples, and transaction count.
    /// </summary>
    public class RpcClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;

        /// <summary>
        /// Default Solana mainnet RPC endpoint.
        /// TODO: replace with actual endpoint if rate-limited.
        /// </summary>
        public const string DefaultEndpoint = "https://api.mainnet-beta.solana.com";

        public RpcClient(string? endpoint = null)
        {
            _endpoint = endpoint ?? DefaultEndpoint;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("Content-Type", "application/json");
        }

        /// <summary>
        /// Sends a JSON-RPC request to the Solana node.
        /// </summary>
        private async Task<T?> SendRequestAsync<T>(string method, params object?[] parameters)
        {
            try
            {
                var request = new
                {
                    jsonrpc = "2.0",
                    id = 1,
                    method = method,
                    @params = parameters
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_endpoint, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var responseDoc = JsonDocument.Parse(responseJson);

                if (responseDoc.RootElement.TryGetProperty("result", out var result))
                {
                    return result.Deserialize<T>();
                }

                return default;
            }
            catch (HttpRequestException)
            {
                // HTTP error (e.g., 500, 503, connection refused)
                return default;
            }
            catch (TaskCanceledException)
            {
                // Request timeout
                return default;
            }
            catch (JsonException)
            {
                // Invalid JSON response
                return default;
            }
        }

        /// <summary>
        /// Calls getHealth to check node health status.
        /// </summary>
        public async Task<string?> GetHealthAsync()
        {
            return await SendRequestAsync<string>("getHealth");
        }

        /// <summary>
        /// Calls getSlot to get the current slot number.
        /// </summary>
        public async Task<ulong?> GetSlotAsync()
        {
            return await SendRequestAsync<ulong>("getSlot");
        }

        /// <summary>
        /// Calls getEpochInfo to get current epoch information.
        /// </summary>
        public async Task<EpochInfo?> GetEpochInfoAsync()
        {
            return await SendRequestAsync<EpochInfo>("getEpochInfo");
        }

        /// <summary>
        /// Calls getRecentPerformanceSamples to get recent performance samples.
        /// </summary>
        /// <param name="limit">Maximum number of samples to return.</param>
        public async Task<PerformanceSample[]?> GetRecentPerformanceSamplesAsync(int limit)
        {
            return await SendRequestAsync<PerformanceSample[]>("getRecentPerformanceSamples", limit);
        }

        /// <summary>
        /// Calls getTransactionCount to get the total transaction count.
        /// </summary>
        public async Task<ulong?> GetTransactionCountAsync()
        {
            return await SendRequestAsync<ulong>("getTransactionCount");
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    public class EpochInfo
    {
        public ulong Epoch { get; set; }
        public ulong SlotIndex { get; set; }
        public ulong SlotCount { get; set; }
        public ulong BlockHeight { get; set; }
        public ulong TransactionCount { get; set; }
        public ulong AbsolutelySafeSlot { get; set; }
    }

    public class PerformanceSample
    {
        public ulong Slot { get; set; }
        public ulong NumTransactions { get; set; }
        public ulong NumSlots { get; set; }
    }
}