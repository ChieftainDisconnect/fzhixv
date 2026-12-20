// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Mexc.Net.Enums
{
    /// <summary>
    /// Trade type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<TradeType>))]
    public enum TradeType
    {
        /// <summary>
        /// ["<c>ASK</c>"] Ask
        /// </summary>
        [Map("ASK")]
        Ask,
        /// <summary>
        /// ["<c>BID</c>"] Bid
        /// </summary>
        [Map("BID")]
        Bid
    }
}
