/* Test: order condition bugs C4, C5, and H6
 *
 * C4: OrderCondition::create() returns nullptr for unknown types; the caller
 *     in EOrderDecoder must not dereference it.
 * C5: PriceCondition::strTriggerMethod() must not index out of bounds when
 *     m_triggerMethod has an invalid value.
 * H6: All condition classes must initialize their numeric/bool members.
 */

#include "OrderCondition.h"
#include "PriceCondition.h"
#include "VolumeCondition.h"
#include "MarginCondition.h"
#include "PercentChangeCondition.h"
#include "ContractCondition.h"
#include "OperatorCondition.h"
#include "ExecutionCondition.h"
#include "TimeCondition.h"
#include "EDecoder.h"
#include "EClient.h"

#include <cassert>
#include <cstdio>
#include <cstring>
#include <string>

// ---- Stubs for EDecoder/EClient symbols used by condition read/writeExternal ----
// These are not exercised by the tests but are needed to link the condition .cpp files.

bool EDecoder::DecodeField(std::string& v, const char*& ptr, const char* endPtr) {
    if (ptr >= endPtr) return false;
    const char* nul = (const char*)memchr(ptr, '\0', endPtr - ptr);
    if (!nul) return false;
    v.assign(ptr, nul);
    ptr = nul + 1;
    return true;
}

bool EDecoder::DecodeField(bool& v, const char*& ptr, const char* endPtr) {
    int tmp = 0;
    if (ptr >= endPtr) return false;
    const char* nul = (const char*)memchr(ptr, '\0', endPtr - ptr);
    if (!nul) return false;
    tmp = atoi(ptr);
    v = (tmp != 0);
    ptr = nul + 1;
    return true;
}

bool EDecoder::DecodeField(int& v, const char*& ptr, const char* endPtr) {
    if (ptr >= endPtr) return false;
    const char* nul = (const char*)memchr(ptr, '\0', endPtr - ptr);
    if (!nul) return false;
    v = atoi(ptr);
    ptr = nul + 1;
    return true;
}

template<> void EClient::EncodeField<std::string>(std::ostream&, std::string) {}
template<> void EClient::EncodeField<bool>(std::ostream&, bool) {}
template<> void EClient::EncodeField<int>(std::ostream&, int) {}

static int failures = 0;

#define CHECK(cond, msg) do { \
    if (!(cond)) { \
        printf("FAIL: %s\n", msg); \
        failures++; \
    } else { \
        printf("PASS: %s\n", msg); \
    } \
} while(0)

// ---- C4: create() returns nullptr for unknown types ----

static void test_create_unknown_type_returns_null() {
    // Type 0 is not in the enum {1,3,4,5,6,7}
    OrderCondition* p = OrderCondition::create((OrderCondition::OrderConditionType)0);
    CHECK(p == nullptr, "create(type=0) returns nullptr");
    delete p;

    p = OrderCondition::create((OrderCondition::OrderConditionType)2);
    CHECK(p == nullptr, "create(type=2) returns nullptr");
    delete p;

    p = OrderCondition::create((OrderCondition::OrderConditionType)8);
    CHECK(p == nullptr, "create(type=8) returns nullptr");
    delete p;

    p = OrderCondition::create((OrderCondition::OrderConditionType)-1);
    CHECK(p == nullptr, "create(type=-1) returns nullptr");
    delete p;

    p = OrderCondition::create((OrderCondition::OrderConditionType)999);
    CHECK(p == nullptr, "create(type=999) returns nullptr");
    delete p;
}

// ---- C4: create() returns valid objects for known types ----

static void test_create_known_types() {
    OrderCondition* p;

    p = OrderCondition::create(OrderCondition::Price);
    CHECK(p != nullptr, "create(Price) returns non-null");
    CHECK(p->type() == OrderCondition::Price, "create(Price) has correct type");
    delete p;

    p = OrderCondition::create(OrderCondition::Time);
    CHECK(p != nullptr, "create(Time) returns non-null");
    CHECK(p->type() == OrderCondition::Time, "create(Time) has correct type");
    delete p;

    p = OrderCondition::create(OrderCondition::Margin);
    CHECK(p != nullptr, "create(Margin) returns non-null");
    delete p;

    p = OrderCondition::create(OrderCondition::Execution);
    CHECK(p != nullptr, "create(Execution) returns non-null");
    delete p;

    p = OrderCondition::create(OrderCondition::Volume);
    CHECK(p != nullptr, "create(Volume) returns non-null");
    delete p;

    p = OrderCondition::create(OrderCondition::PercentChange);
    CHECK(p != nullptr, "create(PercentChange) returns non-null");
    delete p;
}

// ---- C5: strTriggerMethod() bounds check ----

static void test_strTriggerMethod_valid_values() {
    PriceCondition pc;

    pc.triggerMethod(PriceCondition::Default);
    CHECK(pc.strTriggerMethod() == "default", "triggerMethod(Default) -> 'default'");

    pc.triggerMethod(PriceCondition::DoubleBidAsk);
    CHECK(pc.strTriggerMethod() == "double bid/ask", "triggerMethod(DoubleBidAsk) -> 'double bid/ask'");

    pc.triggerMethod(PriceCondition::Last);
    CHECK(pc.strTriggerMethod() == "last", "triggerMethod(Last) -> 'last'");

    pc.triggerMethod(PriceCondition::DoubleLast);
    CHECK(pc.strTriggerMethod() == "double last", "triggerMethod(DoubleLast) -> 'double last'");

    pc.triggerMethod(PriceCondition::BidAsk);
    CHECK(pc.strTriggerMethod() == "bid/ask", "triggerMethod(BidAsk) -> 'bid/ask'");

    pc.triggerMethod(PriceCondition::LastBidAsk);
    CHECK(pc.strTriggerMethod() == "last of bid/ask", "triggerMethod(LastBidAsk) -> 'last of bid/ask'");

    pc.triggerMethod(PriceCondition::MidPoint);
    CHECK(pc.strTriggerMethod() == "mid-point", "triggerMethod(MidPoint) -> 'mid-point'");
}

static void test_strTriggerMethod_oob_values() {
    PriceCondition pc;

    pc.triggerMethod(-1);
    CHECK(pc.strTriggerMethod() == "", "triggerMethod(-1) -> empty (no crash)");

    pc.triggerMethod(9);
    CHECK(pc.strTriggerMethod() == "", "triggerMethod(9) -> empty (no crash)");

    pc.triggerMethod(100);
    CHECK(pc.strTriggerMethod() == "", "triggerMethod(100) -> empty (no crash)");

    pc.triggerMethod(-999);
    CHECK(pc.strTriggerMethod() == "", "triggerMethod(-999) -> empty (no crash)");
}

// ---- H6: Default-constructed conditions have initialized members ----

static void test_default_initialized_members() {
    {
        PriceCondition pc;
        CHECK(pc.price() == 0.0, "PriceCondition::price() default is 0.0");
        CHECK(pc.triggerMethod() == PriceCondition::Default, "PriceCondition::triggerMethod() default is Default(0)");
    }
    {
        VolumeCondition vc;
        CHECK(vc.volume() == 0, "VolumeCondition::volume() default is 0");
    }
    {
        MarginCondition mc;
        CHECK(mc.percent() == 0, "MarginCondition::percent() default is 0");
    }
    {
        // PercentChangeCondition already initializes (pre-existing)
        PercentChangeCondition pcc;
        CHECK(pcc.changePercent() == UNSET_DOUBLE,
              "PercentChangeCondition::changePercent() is UNSET_DOUBLE");
    }
}

int main() {
    printf("=== Order Conditions Tests ===\n\n");

    printf("--- C4: create() with unknown types ---\n");
    test_create_unknown_type_returns_null();

    printf("\n--- C4: create() with known types ---\n");
    test_create_known_types();

    printf("\n--- C5: strTriggerMethod() valid values ---\n");
    test_strTriggerMethod_valid_values();

    printf("\n--- C5: strTriggerMethod() OOB values ---\n");
    test_strTriggerMethod_oob_values();

    printf("\n--- H6: default-initialized members ---\n");
    test_default_initialized_members();

    printf("\n=== Results: %d failures ===\n", failures);
    return failures;
}
