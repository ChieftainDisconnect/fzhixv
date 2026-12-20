// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Sockets.Models
{
    internal record MexcFuturesUpdate
    {
        [JsonPropertyName("channel")]
        public string Channel { get; set; } = string.Empty;
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }
        [JsonPropertyName("ts")]
        public DateTime Timestamp { get; set; }
    }

    internal record MexcFuturesUpdate<T> : MexcFuturesUpdate
    {
        [JsonPropertyName("data")]
        public T Data { get; set; } = default!;
    }
}
