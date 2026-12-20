// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Converters;

namespace Mexc.Net.Objects.Models.Spot
{
    /// <summary>
    /// An entry in the order book
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<MexcOrderBookEntry>))]
    [SerializationModel]
    public record MexcOrderBookEntry : ISymbolOrderBookEntry
    {
        /// <summary>
        /// The price of this order book entry
        /// </summary>
        [ArrayProperty(0)]
        public decimal Price { get; set; }
        /// <summary>
        /// The quantity of this price in the order book
        /// </summary>
        [ArrayProperty(1), JsonConverter(typeof(BigDecimalConverter))]
        public decimal Quantity { get; set; }
    }
}
