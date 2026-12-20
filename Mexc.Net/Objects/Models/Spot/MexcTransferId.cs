// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Spot
{
    /// <summary>
    /// Transfer id
    /// </summary>
    [SerializationModel]
    public record MexcTransferId
    {
        /// <summary>
        /// ["<c>tranId</c>"] Transfer id
        /// </summary>
        [JsonPropertyName("tranId")]
        public string TransferId { get; set; } = string.Empty;
    }
}
