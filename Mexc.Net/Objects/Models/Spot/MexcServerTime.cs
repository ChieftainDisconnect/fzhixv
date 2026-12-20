// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Spot
{
    /// <summary>
    /// Server time
    /// </summary>
    [SerializationModel]
    public record MexcServerTime
    {
        /// <summary>
        /// ["<c>serverTime</c>"] Current server time
        /// </summary>
        [JsonPropertyName("serverTime")]
        public DateTime ServerTime { get; set; }
    }
}
