// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Spot
{
    [SerializationModel]
    internal record MexcListenKey
    {
        [JsonPropertyName("listenKey")]
        public string ListenKey { get; set; } = string.Empty;
    }
}
