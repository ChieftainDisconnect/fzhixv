// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Futures
{
    /// <summary>
    /// Auto deleverage update
    /// </summary>
    public record MexcAdlUpdate
    {
        /// <summary>
        /// ["<c>adlLevel</c>"] Adl level
        /// </summary>
        [JsonPropertyName("adlLevel")]
        public int AdlLevel { get; set; }
        /// <summary>
        /// ["<c>positionId</c>"] Position id
        /// </summary>
        [JsonPropertyName("positionId")]
        public long PositionId { get; set; }
    }
}
