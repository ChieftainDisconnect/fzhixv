// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿namespace Mexc.Net.Objects.Models.Spot
{
    internal record MexcAccountBalances
    {
        [JsonPropertyName("balances")]
        public MexcAccountBalance[] Balances { get; set; } = [];
    }
}
