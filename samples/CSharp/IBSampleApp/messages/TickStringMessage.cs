/* Copyright (C) 2026 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
 * and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable. */

using IBApi;

namespace IBSampleApp.messages
{
    class TickStringMessage : MarketDataMessage
    {
        public TickStringMessage(int requestId, int field, string value)
            : base(requestId, field)
        {
            Value = value;
        }

        public string Value { get; set; }
    }
}
