/* Copyright (C) 2024 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
 * and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable. */

package com.ib.client;

public class OrderCancel {
    final public static String EMPTY_STR = "";

    private String m_manualOrderCancelTime;

    // getters
    public String manualOrderCancelTime() { return m_manualOrderCancelTime; }

    // setters
    public void manualOrderCancelTime(String v) { m_manualOrderCancelTime = v; }

    public OrderCancel() {
        this(EMPTY_STR); 
    }

    public OrderCancel(String manualOrderCancelTime) {
        m_manualOrderCancelTime = manualOrderCancelTime;
    }

    @Override
    public boolean equals(Object p_other) {
        if (this == p_other) {
            return true;
        }
        if (!(p_other instanceof OrderCancel)) {
            return false;
        }
        OrderCancel l_theOther = (OrderCancel)p_other;

        if (Util.StringCompare(m_manualOrderCancelTime, l_theOther.m_manualOrderCancelTime) != 0
            ) {
            return false;
        }

        return true;
    }
}
