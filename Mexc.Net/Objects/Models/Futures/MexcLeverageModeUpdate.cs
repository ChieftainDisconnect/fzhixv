// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mexc.Net.Objects.Models.Futures
{
    /// <summary>
    /// Leverage mode update
    /// </summary>
    public record MexcLeverageModeUpdate
    {
        /// <summary>
        /// ["<c>lm</c>"] Leverage mode
        /// </summary>
        [JsonPropertyName("lm")]
        public int PositionMode { get; set; }
    }
}
