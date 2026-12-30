#!/usr/bin/env python3
"""Seed demo data for FMCG portal + auth tenant. Requires APIs on :8080 and :8081."""
from __future__ import annotations
import json, urllib.request, urllib.error
from datetime import datetime, timezone

AUTH = "http://127.0.0.1:8080/api/v1"
PORTAL = "http://127.0.0.1:8081/api/v1"
EMAIL = "admin@authentication.local"
PASSWORD = "ChangeMe!12345"

def req(method, url, token=None, body=None):
    data = None if body is None else json.dumps(body).encode()
    headers = {"Content-Type": "application/json", "Accept": "application/json"}
    if token:
        headers["Authorization"] = f"Bearer {token}"
    r = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(r, timeout=60) as res:
            raw = res.read().decode()
            return res.status, json.loads(raw) if raw else {}
    except urllib.error.HTTPError as e:
        raw = e.read().decode()
        try:
            j = json.loads(raw)
        except Exception:
            j = {"message": raw[:500]}
        return e.code, j

def ok(st, resp, label):
    if 200 <= st < 300 and resp.get("success", True) is not False:
        print(f"  OK  {label}")
        return resp.get("data")
    print(f"  FAIL {label}: {st} {resp.get('message') or resp}")
    return None

def main():
    st, login = req("POST", f"{AUTH}/auth/login", body={"email": EMAIL, "password": PASSWORD})
    if st != 200:
        raise SystemExit(f"Login failed: {st} {login}")
    token = login["data"]["tokens"]["accessToken"]
    user = login["data"].get("user") or {}
    uid = user.get("id")
    print(f"Logged in tenant={user.get('tenantId')} user={uid}")

    def g(path, **q):
        qs = "&".join(f"{k}={v}" for k, v in q.items())
        return req("GET", f"{PORTAL}{path}" + (f"?{qs}" if qs else ""), token)

    def post(path, body, label):
        return ok(*req("POST", f"{PORTAL}{path}", token, body), label) if False else ok(
            *req("POST", f"{PORTAL}{path}", token, body)[:2], label
        )

    def post(path, body, label):
        st, r = req("POST", f"{PORTAL}{path}", token, body)
        return ok(st, r, label)

    def items(path, **q):
        st, r = g(path, **q)
        d = r.get("data") if st == 200 else None
        if isinstance(d, list):
            return d
        if isinstance(d, dict):
            return d.get("items") or []
        return []

    def total(path):
        st, r = g(path, page=1, pageSize=1)
        d = r.get("data") if st == 200 else None
        if isinstance(d, dict) and "totalCount" in d:
            return d["totalCount"]
        if isinstance(d, list):
            return len(d)
        st, r = g(path)
        d = r.get("data") if st == 200 else None
        return len(d) if isinstance(d, list) else 0

    now = datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")

    print("\n== DMS ==")
    dists = []
    for code, name, region in [
        ("DIST-HN01", "NPP Hà Nội 01", "HN"),
        ("DIST-HCM01", "NPP TP.HCM 01", "HCM"),
        ("DIST-DN01", "NPP Đà Nẵng 01", "DN"),
    ]:
        found = next((x for x in items("/dms/distributors", search=code, page=1, pageSize=20) if x.get("code") == code), None)
        if found:
            print(f"  skip {code}")
            dists.append(found)
        else:
            d = post("/dms/distributors", {
                "code": code, "name": name, "regionCode": region,
                "phone": "0901000001", "email": f"{code.lower()}@demo.local",
                "address": f"Địa chỉ {name}", "taxCode": f"{abs(hash(code)) % 10**10:010d}",
            }, f"distributor {code}")
            if d:
                dists.append(d)
    if not dists:
        raise SystemExit("No distributors")

    outlets = []
    for dist in dists:
        for j in range(1, 3):
            code = f"OUT-{dist['code'][-4:]}-{j:02d}"
            found = next((x for x in items("/dms/outlets", search=code, page=1, pageSize=20) if x.get("code") == code), None)
            if found:
                outlets.append(found)
                continue
            o = post("/dms/outlets", {
                "distributorId": dist["id"], "code": code, "name": f"Outlet {code}",
                "regionCode": dist.get("regionCode") or "HN", "areaCode": f"A{j}",
                "phone": "0902000001", "address": f"Số {j} Demo",
                "latitude": 21.0 + j * 0.01, "longitude": 105.8,
            }, f"outlet {code}")
            if o:
                outlets.append(o)

    d0 = dists[0]
    outs0 = [o for o in outlets if o.get("distributorId") == d0["id"]]
    if total("/dms/routes") == 0:
        post("/dms/routes", {
            "distributorId": d0["id"], "code": "RT-HN-01", "name": "Tuyến HN sáng",
            "regionCode": "HN", "assignedSalesRepUserId": uid,
            "outletIds": [o["id"] for o in outs0[:2]],
        }, "route")

    skus = [
        ("SKU-COLA-330", "Coca Cola 330ml", 1200, 8500),
        ("SKU-PEPSI-330", "Pepsi 330ml", 900, 8000),
        ("SKU-SNACK-A", "Snack Khoai A", 500, 15000),
        ("SKU-MILK-1L", "Sữa tươi 1L", 400, 32000),
    ]
    if total("/dms/inventory") < 4:
        for dist in dists:
            for sku, name, qty, _ in skus:
                post("/dms/inventory", {
                    "distributorId": dist["id"], "sku": sku, "productName": name,
                    "onHandQty": qty, "uom": "EA",
                }, f"inv {dist['code']} {sku}")

    if total("/dms/visits") == 0 and outs0:
        post("/dms/visits", {
            "distributorId": d0["id"], "outletId": outs0[0]["id"], "salesRepUserId": uid,
            "plannedAtUtc": now, "notes": "Visit demo seed",
        }, "visit")

    if total("/dms/sales-orders") == 0:
        for i, o in enumerate(outs0[:2], 1):
            post("/dms/sales-orders", {
                "orderNumber": f"FO-SEED-{i:03d}", "distributorId": d0["id"], "outletId": o["id"],
                "notes": "seed", "lines": [
                    {"sku": "SKU-COLA-330", "productName": "Coca Cola 330ml", "quantity": 24, "unitPrice": 8500},
                    {"sku": "SKU-SNACK-A", "productName": "Snack Khoai A", "quantity": 10, "unitPrice": 15000},
                ],
            }, f"FO-SEED-{i:03d}")

    if total("/dms/sell-transactions") == 0:
        post("/dms/sell-transactions", {
            "direction": "SellIn", "distributorId": d0["id"], "documentNo": "SI-SEED-001",
            "documentDateUtc": now, "sku": "SKU-COLA-330", "productName": "Coca Cola 330ml",
            "quantity": 500, "unitPrice": 7000,
        }, "sell-in")
        post("/dms/sell-transactions", {
            "direction": "SellOut", "distributorId": d0["id"],
            "outletId": outs0[0]["id"] if outs0 else None, "documentNo": "SO-SEED-001",
            "documentDateUtc": now, "sku": "SKU-COLA-330", "productName": "Coca Cola 330ml",
            "quantity": 48, "unitPrice": 8500,
        }, "sell-out")

    if total("/dms/targets") == 0:
        post("/dms/targets", {"period": "2026-01", "targetValue": 500_000_000, "metric": "REVENUE", "distributorId": d0["id"]}, "target")
    if total("/dms/returns") == 0:
        post("/dms/returns", {
            "distributorId": d0["id"], "returnNumber": "DR-SEED-001", "reason": "Hàng cận date",
            "sku": "SKU-PEPSI-330", "quantity": 12,
            "outletId": outs0[0]["id"] if outs0 else None, "notes": "seed",
        }, "dms return")

    for i, d in enumerate(dists):
        stc, rc = g(f"/dms/credit/{d['id']}")
        if not (stc == 200 and rc.get("data")):
            post("/dms/credit", {
                "distributorId": d["id"], "limitAmount": 200_000_000 - i * 20_000_000,
                "outstandingAmount": 10_000_000 * (i + 1), "currency": "VND",
            }, f"credit {d['code']}")

    print("\n== OMS / WMS / Trade ==")
    oms_whs = items("/oms/warehouses")
    if not oms_whs:
        for code, name, addr in [
            ("OMS-WH-HN", "Kho fulfill Hà Nội", "KCN Bắc Thăng Long"),
            ("OMS-WH-HCM", "Kho fulfill HCM", "KCN Tân Bình"),
        ]:
            post("/oms/warehouses", {"code": code, "name": name, "address": addr}, code)
        oms_whs = items("/oms/warehouses")

    if total("/oms/orders") == 0 and oms_whs:
        orders = []
        for i, name in enumerate(["Siêu thị Mini A", "Cửa hàng B", "CH Cầu Giấy"], 1):
            o = post("/oms/orders", {
                "orderNumber": f"OMS-SEED-{i:03d}", "customerName": name,
                "channel": "DMS" if i < 3 else "WEB", "externalOrderId": f"EXT-{i:03d}",
                "idempotencyKey": f"seed-oms-{i}", "shippingAddress": f"Địa chỉ {name}",
                "lines": [
                    {"sku": "SKU-COLA-330", "productName": "Coca Cola 330ml", "quantity": 100, "unitPrice": 8500},
                    {"sku": "SKU-MILK-1L", "productName": "Sữa tươi 1L", "quantity": 40, "unitPrice": 32000},
                ],
            }, f"OMS-SEED-{i:03d}")
            if o:
                orders.append(o)
        if orders:
            oid = orders[0]["id"]
            wh = oms_whs[0]["id"]
            post(f"/oms/orders/{oid}/submit", {}, "submit")
            post(f"/oms/orders/{oid}/confirm", {}, "confirm")
            post(f"/oms/orders/{oid}/allocate", {"warehouseId": wh}, "allocate")
            ful = post("/oms/fulfillments", {"orderId": oid, "warehouseId": wh, "fulfillmentNumber": "FF-SEED-001"}, "FF")
            if ful:
                fid = ful["id"]
                for step in ["start-picking", "complete-picking", "start-packing", "complete-packing"]:
                    post(f"/oms/fulfillments/{fid}/{step}", {}, step)
                ship = post("/oms/shipments", {
                    "orderId": oid, "shipmentNumber": "SHP-SEED-001", "carrier": "GHN",
                    "fulfillmentId": fid, "trackingNumber": "GHNSEED001",
                }, "shipment")
                if ship:
                    post(f"/oms/shipments/{ship['id']}/status", {"status": "InTransit"}, "in-transit")
                    post(f"/oms/shipments/{ship['id']}/status", {"status": "Delivered", "podNote": "OK"}, "delivered")
            if len(orders) > 1:
                post(f"/oms/orders/{orders[1]['id']}/submit", {}, "submit2")
                post("/oms/exceptions", {
                    "orderId": orders[1]["id"], "type": "SHORT_PICK",
                    "title": "Thiếu hàng", "description": "seed", "priority": 2,
                }, "exception")

    # ensure at least one OMS return on delivered order
    if total("/oms/returns") == 0:
        delivered = next((o for o in items("/oms/orders", page=1, pageSize=20) if o.get("status") == "Delivered"), None)
        if delivered:
            ret = post("/oms/returns", {
                "orderId": delivered["id"], "returnNumber": "OR-SEED-001",
                "reason": "Hỏng bao bì", "sku": "SKU-COLA-330", "quantity": 5,
            }, "oms return")
            if ret:
                post(f"/oms/returns/{ret['id']}/approve", {}, "return approve")
                post(f"/oms/returns/{ret['id']}/refund", {"amount": 42500, "method": "CREDIT_NOTE"}, "refund")

    wms = items("/wms/warehouses")
    if not wms:
        post("/wms/warehouses", {"code": "WMS-HN-01", "name": "Kho vật lý HN 01", "address": "Sóc Sơn"}, "WMS-HN")
        post("/wms/warehouses", {"code": "WMS-HCM-01", "name": "Kho vật lý HCM 01", "address": "Củ Chi"}, "WMS-HCM")
        wms = items("/wms/warehouses")
    if wms and total("/wms/locations") == 0:
        for code, typ in [("RCV-01", "RECEIVING"), ("ST-A-01", "STORAGE"), ("PICK-01", "PICKING")]:
            post("/wms/locations", {"warehouseId": wms[0]["id"], "code": code, "type": typ}, code)
    if wms and total("/wms/stock") == 0:
        for sku, name, qty, _ in skus:
            post("/wms/stock", {"warehouseId": wms[0]["id"], "sku": sku, "productName": name, "onHand": qty * 2, "lot": "LOT-SEED"}, sku)

    if wms and total("/wms/goods-receipts") == 0:
        gr = post("/wms/goods-receipts", {
            "warehouseId": wms[0]["id"], "documentNo": "GR-SEED-001", "sku": "SKU-COLA-330",
            "quantity": 200, "lot": "LOT-NEW", "productName": "Coca Cola 330ml",
        }, "GR")
        if gr:
            post(f"/wms/goods-receipts/{gr['id']}/confirm", {}, "GR confirm")

    if len(wms) >= 2 and total("/wms/transfers") == 0:
        post("/wms/stock", {"warehouseId": wms[1]["id"], "sku": "SKU-COLA-330", "productName": "Coca Cola 330ml", "onHand": 50}, "stock B")
        tr = post("/wms/transfers", {
            "fromWarehouseId": wms[0]["id"], "toWarehouseId": wms[1]["id"],
            "documentNo": "TR-SEED-001", "sku": "SKU-COLA-330", "quantity": 30,
        }, "transfer")
        if tr:
            post(f"/wms/transfers/{tr['id']}/approve", {}, "transfer approve")

    oms_whs = items("/oms/warehouses")
    if oms_whs and wms and not items("/platform/warehouse-links"):
        post("/platform/warehouse-links", {
            "omsWarehouseId": oms_whs[0]["id"], "wmsWarehouseId": wms[0]["id"],
        }, "OMS↔WMS link")

    base = "/trade"
    if total(f"{base}/campaigns") == 0 and total("/tms/campaigns") == 0:
        camp = post(f"{base}/campaigns", {
            "code": "CMP-TET-2026", "name": "Chiến dịch Tết 2026",
            "startDateUtc": "2026-01-01T00:00:00Z", "endDateUtc": "2026-02-28T00:00:00Z",
            "budget": 500_000_000, "brand": "DemoBrand", "objective": "Visibility Tết",
        }, "campaign")
        if not camp:
            base = "/tms"
            camp = post(f"{base}/campaigns", {
                "code": "CMP-TET-2026", "name": "Chiến dịch Tết 2026",
                "startDateUtc": "2026-01-01T00:00:00Z", "endDateUtc": "2026-02-28T00:00:00Z",
                "budget": 500_000_000, "brand": "DemoBrand", "objective": "Visibility Tết",
            }, "campaign /tms")
        if camp:
            for s in ("submit", "approve", "publish"):
                post(f"{base}/campaigns/{camp['id']}/{s}", {}, s)
            promo = post(f"{base}/promotions", {
                "code": "PROMO-10PCT", "name": "Giảm 10%", "mechanism": "PERCENT", "value": 10,
                "startDateUtc": "2026-01-01T00:00:00Z", "endDateUtc": "2026-12-31T00:00:00Z",
                "campaignId": camp["id"],
            }, "promo")
            if promo:
                post(f"{base}/promotions/{promo['id']}/activate", {}, "promo on")
            bud = post(f"{base}/budgets", {"period": "2026-Q1", "approvedBudget": 800_000_000, "category": "TRADE"}, "budget")
            if bud:
                post(f"{base}/budgets/{bud['id']}/commit", {"amount": 100_000_000}, "commit")
                post(f"{base}/budgets/{bud['id']}/actual", {"amount": 25_000_000}, "actual")
            post(f"{base}/posm", {
                "code": "POSM-STAND-01", "name": "Standee Tết lớn", "unitCost": 450000,
                "type": "DISPLAY", "onHandQty": 80,
            }, "posm")
            claim = post(f"{base}/claims", {
                "claimNumber": "CL-SEED-001", "costType": "POSM", "amount": 15_000_000,
                "campaignId": camp["id"], "notes": "seed",
            }, "claim")
            if claim:
                post(f"{base}/claims/{claim['id']}/submit", {}, "claim submit")
                post(f"{base}/claims/{claim['id']}/approve", {}, "claim approve")
            post(f"{base}/executions", {
                "title": "Check trưng bày Tết", "assigneeUserId": uid, "campaignId": camp["id"],
                "outletId": outs0[0]["id"] if outs0 else None,
                "checklistJson": '{"shelf":true,"posm":true}',
            }, "execution")

    if total("/platform/feature-flags") == 0 or len(items("/platform/feature-flags")) < 1:
        for k, en, desc in [
            ("AUTO_DMS_OMS", True, "Đẩy đơn DMS → OMS"),
            ("CREDIT_HARD_BLOCK", False, "Chặn vượt credit"),
            ("GPS_HARD_CHECKIN", False, "Bắt buộc GPS"),
        ]:
            post("/platform/feature-flags", {"flagKey": k, "enabled": en, "description": desc}, k)

    if len(items("/platform/notifications")) == 0:
        post("/platform/notifications", {
            "userId": uid, "type": "INFO", "title": "Seed hoàn tất",
            "body": "Dữ liệu demo sẵn sàng.", "link": "/home",
        }, "notification")

    # optional push field order
    fos = items("/dms/sales-orders", page=1, pageSize=5)
    if fos:
        st, r = req("POST", f"{PORTAL}/dms/sales-orders/{fos[0]['id']}/push-to-oms", token, {})
        if 200 <= st < 300:
            print("  OK  push DMS→OMS")

    print("\n== SUMMARY ==")
    for label, path in [
        ("distributors", "/dms/distributors"), ("outlets", "/dms/outlets"),
        ("field orders", "/dms/sales-orders"), ("oms orders", "/oms/orders"),
        ("oms returns", "/oms/returns"), ("wms stock", "/wms/stock"),
        ("campaigns", "/trade/campaigns"), ("carriers", "/transport/carriers"),
    ]:
        print(f"  {label}: {total(path) if 'carriers' not in path else len(items(path))}")
    print("\nLogin:", EMAIL, "/", PASSWORD)
    print("Portal: http://localhost:4300")

if __name__ == "__main__":
    main()
