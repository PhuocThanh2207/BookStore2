# -*- coding: utf-8 -*-
"""
Kiem tra tu dong REST API (R18) + bao mat dang nhap cua BookStore2.
Chay khi web dang chay o http://localhost:8086 va CSDL co du lieu mau:
    python Tests/api_test.py
Tai khoan dung: khach / 123456, admin / 123456 (du lieu mau trong BOOKSTORE.sql).
Script tao 1 don thu, huy no, roi bao lai cac du lieu can don (so don thu tao ra).
Chi dung thu vien chuan (urllib), khong can cai them.
"""
import html, http.cookiejar, json, re, sys, urllib.error, urllib.parse, urllib.request

BASE = "http://localhost:8086"
AJAX = {"X-Requested-With": "XMLHttpRequest", "Content-Type": "application/json", "Accept": "application/json"}
results = []


class Client:
    def __init__(self):
        self.jar = http.cookiejar.CookieJar()
        self.op = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(self.jar))

    def call(self, method, path, body=None, headers=None):
        data = json.dumps(body).encode() if body is not None else (b"" if method in ("POST", "PUT") else None)
        req = urllib.request.Request(BASE + path, data=data, method=method, headers=headers or {})
        try:
            with self.op.open(req) as r:
                return r.status, r.read().decode("utf-8", "replace")
        except urllib.error.HTTPError as e:
            return e.code, e.read().decode("utf-8", "replace")

    def api(self, method, path, body=None, ajax=True):
        return self.call(method, "/api/" + path, body, AJAX if ajax else {"Content-Type": "application/json"})

    def session_id(self):
        return next((c.value for c in self.jar if c.name == "ASP.NET_SessionId"), None)

    def login(self, user, pw):
        _, html = self.call("GET", "/Login.aspx")
        fields = dict(re.findall(r'<input type="hidden" name="([^"]+)" id="[^"]*" value="([^"]*)"', html))
        names = re.findall(r'name="([^"]*txtUser)"|name="([^"]*txtPass)"|name="([^"]*btnLogin)"', html)
        u = next(a for a, b, c in names if a); p = next(b for a, b, c in names if b); btn = next(c for a, b, c in names if c)
        fields.update({u: user, p: pw, btn: "Đăng nhập"})
        req = urllib.request.Request(BASE + "/Login.aspx", data=urllib.parse.urlencode(fields).encode(), method="POST",
                                     headers={"Content-Type": "application/x-www-form-urlencoded"})
        with self.op.open(req) as r:
            return r.read().decode("utf-8", "replace")


def check(name, got, expected, extra=""):
    ok = got == expected if not isinstance(expected, (list, tuple)) else got in expected
    results.append(ok)
    print(("  OK   " if ok else "  SAI  ") + name + "  -> " + str(got) + ("" if ok else "  (mong doi " + str(expected) + ")") + (("  " + extra) if extra else ""))


print("== Cong khai (khach vang lai) ==")
g = Client()
check("GET books", g.api("GET", "books?page=1")[0], 200)
s, body = g.api("GET", "books/12"); check("GET books/12", s, 200, "camelCase" if '"title"' in body else "KHONG camelCase")
check("GET books/99999 -> 404", g.api("GET", "books/99999")[0], 404)
s, body = g.api("GET", "books/search?q=toan&grade=9&min=10000&max=20000")
check("GET books/search (ten + lop + gia)", s, 200, "tong " + str(json.loads(body)["books"]["total"]))
check("GET books/search min am -> 400", g.api("GET", "books/search?min=-5")[0], 400)
check("GET books/12/reviews", g.api("GET", "books/12/reviews")[0], 200)
check("GET books/99999/reviews -> 404", g.api("GET", "books/99999/reviews")[0], 404)
check("GET categories", g.api("GET", "categories")[0], 200)
check("GET cart (gio Session)", g.api("GET", "cart")[0], 200)
check("POST cart/items thieu header -> 403 (chong CSRF)", g.api("POST", "cart/items", {"bookId": 12}, ajax=False)[0], 403)
check("POST cart/items sach khong co -> 404", g.api("POST", "cart/items", {"bookId": 99999})[0], 404)
check("POST cart/items so luong 0 -> 400", g.api("POST", "cart/items", {"bookId": 12, "quantity": 0})[0], 400)
check("GET orders/mine chua dang nhap -> 401", g.api("GET", "orders/mine")[0], 401)
check("POST orders chua dang nhap -> 401", g.api("POST", "orders", {})[0], 401)
check("POST admin/orders/1/next chua dang nhap -> 401", g.api("POST", "admin/orders/1/next")[0], 401)
check("POST payments/vnpay/1 chua dang nhap -> 401", g.api("POST", "payments/vnpay/1")[0], 401)
s, body = g.api("GET", "payments/vnpay/ipn?vnp_TxnRef=1-1&vnp_SecureHash=x")
check("GET IPN sai chu ky -> RspCode 97", json.loads(body).get("RspCode"), "97")

print("== Khach hang (khach) ==")
k = Client()
k.call("GET", "/Default.aspx")
before = k.session_id()
k.login("khach", "123456")
after = k.session_id()
check("Dang nhap doi ma phien (chong session fixation)", before != after and after is not None, True)
old = Client(); old.jar.set_cookie(http.cookiejar.Cookie(0, "ASP.NET_SessionId", before, None, False, "localhost", False, False, "/", True, False, None, True, None, None, {}))
check("Ma phien cu khong dung duoc -> 401", old.api("GET", "orders/mine")[0], 401)
check("GET orders/mine", k.api("GET", "orders/mine")[0], 200)
check("GET orders/1 cua nguoi khac -> 404", k.api("GET", "orders/1")[0], 404)
check("POST orders/1/cancel cua nguoi khac -> 404", k.api("POST", "orders/1/cancel", {"reason": "Dat nham"})[0], 404)
check("POST admin/orders/1/next la khach -> 403", k.api("POST", "admin/orders/1/next")[0], 403)
check("POST orders gio trong -> 400", k.api("POST", "orders", {"recipientName": "A", "phone": "0900000002", "address": "Cao Lanh"})[0], 400)
k.api("POST", "cart/items", {"bookId": 12, "quantity": 1})
check("POST orders thieu SDT hop le -> 400", k.api("POST", "orders", {"recipientName": "A", "phone": "123", "address": "Cao Lanh, Dong Thap"})[0], 400)
s, body = k.api("POST", "orders", {"recipientName": "Nguyen Van Khach", "phone": "0900000002", "address": "Phuong 1, TP Cao Lanh"})
check("POST orders (COD)", s, 200)
order_id = json.loads(body).get("orderId") if s == 200 else None
if order_id:
    check("POST orders/{id}/review chua giao -> 400", k.api("POST", "orders/%d/review" % order_id, {"stars": 5})[0], 400)
    check("POST orders/{id}/cancel", k.api("POST", "orders/%d/cancel" % order_id, {"reason": "Dat nham"})[0], 200)
    check("POST orders/{id}/cancel lan 2 -> 400", k.api("POST", "orders/%d/cancel" % order_id, {"reason": "Dat nham"})[0], 400)

print("== Quan tri (admin) ==")
a = Client(); a.login("admin", "123456")
check("GET cart la quan tri -> 403", a.api("GET", "cart")[0], 403)
check("POST admin/orders/99999/next -> 404", a.api("POST", "admin/orders/99999/next")[0], 404)
if order_id:
    check("POST admin/orders/{id}/next don dang cho duyet huy -> 400", a.api("POST", "admin/orders/%d/next" % order_id)[0], 400)
    a.api("POST", "admin/orders/%d/approve-cancel" % order_id)   # duyet huy de hoan kho (khong tinh la 1 phep thu)

s, body = a.api("GET", "admin/dashboard?from=2026-10-15&to=2026-12-14")
check("GET admin/dashboard (quan tri)", s, 200, "doanh thu " + str(json.loads(body)["kpis"]["revenueInRange"]) if s == 200 else "")
check("GET admin/dashboard tu > den -> 400", a.api("GET", "admin/dashboard?from=2026-12-10&to=2026-12-01")[0], 400)
check("GET admin/dashboard la khach -> 403", k.api("GET", "admin/dashboard")[0], 403)

print("== Chat + chatbot ==")
s, body = g.api("POST", "chatbot/ask", {"question": "sach lop 6 bao nhieu tien"})
check("POST chatbot/ask (cong khai)", s, 200, json.loads(body)["text"][:40] if s == 200 else "")
check("GET chat/messages chua dang nhap -> 401", g.api("GET", "chat/messages")[0], 401)
check("POST chat/messages rong -> 400", k.api("POST", "chat/messages", {"content": "  "})[0], 400)
check("GET chat/messages (khach)", k.api("GET", "chat/messages")[0], 200)
check("GET admin/chat/threads la khach -> 403", k.api("GET", "admin/chat/threads")[0], 403)
check("GET admin/chat/threads (quan tri)", a.api("GET", "admin/chat/threads")[0], 200)
check("POST admin/chat/khong-co -> 404", a.api("POST", "admin/chat/khong-co", {"content": "x"})[0], 404)
check("GET chat/messages la quan tri -> 400", a.api("GET", "chat/messages")[0], 400)

print("== Chong do mat khau ==")
t = Client()
for i in range(5): t.login("khong-co-ai", "sai%d" % i)
page = t.login("khong-co-ai", "sai-lan-6")
check("Sai 5 lan -> lan 6 bi tam khoa", "sai quá nhiều lần" in html.unescape(page), True)

print()
print("KET QUA: %d/%d dung" % (sum(results), len(results)))
if order_id: print("Don thu da tao (da huy): #%d" % order_id)
sys.exit(0 if all(results) else 1)
