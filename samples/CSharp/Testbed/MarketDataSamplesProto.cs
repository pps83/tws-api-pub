/* Copyright (C) 2026 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
 * and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable. */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IBApi;

namespace Samples
{
    public class MarketDataSamplesProto
    {
        public static IBApi.protobuf.MarketDataRequest OddLotBidAskQuotesRequest(int reqId, IBApi.protobuf.Contract contract)
        {
            //! [odd_lot_bid_ask_quotes_request]
            IBApi.protobuf.MarketDataRequest marketDataRequestProto = new IBApi.protobuf.MarketDataRequest();
            marketDataRequestProto.ReqId = reqId;
            marketDataRequestProto.Contract = contract;
            marketDataRequestProto.GenericTickList = "787";
            //! [odd_lot_bid_ask_quotes_request]
            return marketDataRequestProto;
        }

        public static IBApi.protobuf.MarketDataRequest RegulatorySnapshotRequest(int reqId, IBApi.protobuf.Contract contract)
        {
            //! [regulatory_snapshot_request]
            IBApi.protobuf.MarketDataRequest marketDataRequestProto = new IBApi.protobuf.MarketDataRequest();
            marketDataRequestProto.ReqId = reqId;
            marketDataRequestProto.Contract = contract;
            marketDataRequestProto.RegulatorySnapshot = true;
            //! [regulatory_snapshot_request]
            return marketDataRequestProto;
        }

        public static IBApi.protobuf.CancelMarketData CancelMarketDataRequest(int reqId)
        {
            //! [cancel_market_data_request]
            IBApi.protobuf.CancelMarketData cancelMarketDataProto = new IBApi.protobuf.CancelMarketData();
            cancelMarketDataProto.ReqId = reqId;
            //! [cancel_market_data_request]
            return cancelMarketDataProto;
        }
    }
}
