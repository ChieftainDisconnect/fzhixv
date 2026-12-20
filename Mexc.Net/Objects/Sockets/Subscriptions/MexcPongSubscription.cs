// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using Mexc.Net.Objects.Sockets.Models;

namespace Mexc.Net.Objects.Sockets.Subscriptions
{
    internal class MexcPongSubscription : SystemSubscription
    {
        public MexcPongSubscription(ILogger logger) : base(logger, false)
        {
            MessageRouter = MessageRouter.CreateVoid<MexcResponse>("pong");
        }
    }
}
