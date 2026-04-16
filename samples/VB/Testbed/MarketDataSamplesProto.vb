' Copyright (C) 2026 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
' and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable.

Imports IBApi

Namespace Samples

    Public Class MarketDataSamplesProto

        Public Shared Function OddLotBidAskQuotesRequest(reqId As Integer, contract As IBApi.protobuf.Contract) As IBApi.protobuf.MarketDataRequest
            '! [odd_lot_bid_ask_quotes_request]
            Dim marketDataRequestProto As New IBApi.protobuf.MarketDataRequest()
            marketDataRequestProto.ReqId = reqId
            marketDataRequestProto.Contract = contract
            marketDataRequestProto.GenericTickList = "787"
            '! [odd_lot_bid_ask_quotes_request]
            Return marketDataRequestProto
        End Function

        Public Shared Function RegulatorySnapshotRequest(reqId As Integer, contract As IBApi.protobuf.Contract) As IBApi.protobuf.MarketDataRequest
            '! [regulatory_snapshot_request]
            Dim marketDataRequestProto As New IBApi.protobuf.MarketDataRequest()
            marketDataRequestProto.ReqId = reqId
            marketDataRequestProto.Contract = contract
            marketDataRequestProto.RegulatorySnapshot = True
            '! [regulatory_snapshot_request]
            Return marketDataRequestProto
        End Function

        Public Shared Function CancelMarketDataRequest(reqId As Integer) As IBApi.protobuf.CancelMarketData
            '! [cancel_market_data_request]
            Dim cancelMarketDataProto As New IBApi.protobuf.CancelMarketData()
            cancelMarketDataProto.ReqId = reqId
            '! [cancel_market_data_request]
            Return cancelMarketDataProto
        End Function

    End Class

End Namespace
