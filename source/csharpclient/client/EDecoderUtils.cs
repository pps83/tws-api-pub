/* Copyright (C) 2025 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
 * and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable. */

namespace IBApi
{
    internal class EDecoderUtils
    {
        public static Contract decodeContract(IBApi.protobuf.Contract contractProto)
        {
            Contract contract = new Contract();
            
            if (contractProto.HasConId)
            {
                contract.ConId = contractProto.ConId;
            }
            if (contractProto.HasSymbol)
            {
                contract.Symbol = contractProto.Symbol;
            }
            if (contractProto.HasSecType)
            {
                contract.SecType = contractProto.SecType;
            }
            if (contractProto.HasLastTradeDateOrContractMonth)
            {
                contract.LastTradeDateOrContractMonth = contractProto.LastTradeDateOrContractMonth;
            }
            if (contractProto.HasStrike)
            {
                contract.Strike = contractProto.Strike;
            }
            if (contractProto.HasRight)
            {
                contract.Right = contractProto.Right;
            }
            if (contractProto.HasMultiplier)
            {
                contract.Multiplier = Util.DoubleMaxString(contractProto.Multiplier);
            }
            if (contractProto.HasExchange)
            {
                contract.Exchange = contractProto.Exchange;
            }
            if (contractProto.HasCurrency)
            {
                contract.Currency = contractProto.Currency;
            }
            if (contractProto.HasLocalSymbol)
            {
                contract.LocalSymbol = contractProto.LocalSymbol;
            }
            if (contractProto.HasTradingClass)
            {
                contract.TradingClass = contractProto.TradingClass;
            }
            return contract;
        }

        public static Execution decodeExecution(IBApi.protobuf.Execution executionProto)
        {
            Execution execution = new Execution();
            if (executionProto.HasOrderId)
            {
                execution.OrderId = executionProto.OrderId;
            }
            if (executionProto.HasClientId)
            {
                execution.ClientId = executionProto.ClientId;
            }
            if (executionProto.HasExecId)
            {
                execution.ExecId = executionProto.ExecId;
            }
            if (executionProto.HasTime)
            {
                execution.Time = executionProto.Time;
            }
            if (executionProto.HasAcctNumber)
            {
                execution.AcctNumber = executionProto.AcctNumber;
            }
            if (executionProto.HasExchange)
            {
                execution.Exchange = executionProto.Exchange;
            }
            if (executionProto.HasSide)
            {
                execution.Side = executionProto.Side;
            }
            if (executionProto.HasShares)
            {
                execution.Shares = Util.StringToDecimal(executionProto.Shares);
            }
            if (executionProto.HasPrice)
            {
                execution.Price = executionProto.Price;
            }
            if (executionProto.HasPermId)
            {
                execution.PermId = executionProto.PermId;
            }
            if (executionProto.HasIsLiquidation)
            {
                execution.Liquidation = executionProto.IsLiquidation ? 1 : 0;
            }
            if (executionProto.HasCumQty)
            {
                execution.CumQty = Util.StringToDecimal(executionProto.CumQty);
            }
            if (executionProto.HasAvgPrice)
            {
                execution.AvgPrice = executionProto.AvgPrice;
            }
            if (executionProto.HasOrderRef)
            {
                execution.OrderRef = executionProto.OrderRef;
            }
            if (executionProto.HasEvRule)
            {
                execution.EvRule = executionProto.EvRule;
            }
            if (executionProto.HasEvMultiplier)
            {
                execution.EvMultiplier = executionProto.EvMultiplier;
            }
            if (executionProto.HasModelCode)
            {
                execution.ModelCode = executionProto.ModelCode;
            }
            if (executionProto.HasLastLiquidity)
            {
                execution.LastLiquidity = new Liquidity(executionProto.LastLiquidity);
            }
            if (executionProto.HasIsPriceRevisionPending)
            {
                execution.PendingPriceRevision = executionProto.IsPriceRevisionPending;
            }
            if (executionProto.HasSubmitter)
            {
                execution.Submitter = executionProto.Submitter;
            }
            if (executionProto.HasOptExerciseOrLapseType)
            {
                execution.OptExerciseOrLapseType = COptionExerciseType.getOptionExerciseType(executionProto.OptExerciseOrLapseType);
            }
            return execution;
        }

    }
}
