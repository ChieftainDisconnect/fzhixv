// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Mexc.Net.Enums
{
    /// <summary>
    /// Position side
    /// </summary>
    [JsonConverter(typeof(EnumConverter<PositionSide>))]
    public enum PositionSide
    {
        /// <summary>
        /// ["<c>1</c>"] Long
        /// </summary>
        [Map("1")]
        Long,
        /// <summary>
        /// ["<c>2</c>"] Short
        /// </summary>
        [Map("2")]
        Short
    }
}
