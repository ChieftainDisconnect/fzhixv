// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Spot
{
    /// <summary>
    /// Universal transfer result
    /// </summary>
    public record MexcUniversalTransferResult
    {
        /// <summary>
        /// ["<c>tranId</c>"] Transaction id
        /// </summary>
        [JsonPropertyName("tranId")]
        public string TransactionId { get; set; } = String.Empty;
    }
}
