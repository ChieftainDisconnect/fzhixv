// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Mexc.Net.Objects.Models.Spot
{
    /// <summary>
    /// Mexc MX deduct status
    /// </summary>
    [SerializationModel]
    public record MexcDeductStatus
    {
        /// <summary>
        /// ["<c>mxDeductEnable</c>"] Is deduction enabled
        /// </summary>
        [JsonPropertyName("mxDeductEnable")]
        public bool MxDeductionEnable { get; set; }
    }
}
