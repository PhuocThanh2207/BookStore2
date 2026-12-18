# -*- coding: utf-8 -*-
"""
Kiem tra phan quyen trang .aspx (R13) theo 3 vai: khach vang lai, khach hang (khach), quan tri (admin).
Chay khi web dang chay o http://localhost:8086:   python Tests/phan_quyen_test.py
Moi trang: mo ra roi xem trinh duyet bi dua toi dau (o lai trang / ve dang nhap / ve trang quan tri).
"""
import http.cookiejar, re, sys, urllib.error, urllib.parse, urllib.request

BASE = "http://localhost:8086"


class Client:
    def __init__(self):
        self.op = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))

    def get(self, path):
        """Tra ve (ma HTTP, duong dan cuoi cung sau khi chuyen huong)."""
        try:
            with self.op.open(BASE + path) as r:
                return r.status, urllib.parse.urlparse(r.geturl()).path.lower(), urllib.parse.urlparse(r.geturl()).query
        except urllib.error.HTTPError as e:
            return e.code, path.lower(), ""

    def login(self, user, pw):
        with self.op.open(BASE + "/Login.aspx") as r:
            page = r.read().decode("utf-8", "replace")
        fields = dict(re.findall(r'<input type="hidden" name="([^"]+)" id="[^"]*" value="([^"]*)"', page))
        u = re.search(r'name="([^"]*txtUser)"', page).group(1)
        p = re.search(r'name="([^"]*txtPass)"', page).group(1)
        b = re.search(r'name="([^"]*btnLogin)"', page).group(1)
        fields.update({u: user, p: pw, b: "Đăng nhập"})
        self.op.open(urllib.request.Request(BASE + "/Login.aspx", data=urllib.parse.urlencode(fields).encode(),
                                            headers={"Content-Type": "application/x-www-form-urlencoded"}))
        return self


# trang -> ket qua mong doi cho (khach vang lai, khach hang, quan tri)
# "ok" = mo duoc; "login" = ve trang dang nhap; "denied" = ve dang nhap kem bao khong du quyen; "admin" = ve trang quan tri
PAGES = [
    ("/Default.aspx",          ("ok", "ok", "ok")),
    ("/BookLists.aspx?id=9",   ("ok", "ok", "ok")),
    ("/ViewBook.aspx?id=35",   ("ok", "ok", "ok")),
    ("/Cart.aspx",             ("ok", "ok", "admin")),   # quan tri khong mua hang
    ("/Account.aspx",          ("login", "ok", "ok")),
    ("/Checkout.aspx",         ("login", "ok", "admin")),
    ("/Orders.aspx",           ("login", "ok", "admin")),
    ("/admin/Default.aspx",    ("login", "denied", "ok")),
    ("/admin/Categories.aspx", ("login", "denied", "ok")),
    ("/admin/Books.aspx",      ("login", "denied", "ok")),
    ("/admin/BookEdit.aspx",   ("login", "denied", "ok")),
    ("/admin/Orders.aspx",     ("login", "denied", "ok")),
    ("/admin/Accounts.aspx",   ("login", "denied", "ok")),
    ("/admin/Chat.aspx",       ("login", "denied", "ok")),
    ("/admin/Dashboard.aspx",  ("login", "denied", "ok")),
]


def outcome(client, path):
    code, final, query = client.get(path)
    if code != 200: return "HTTP %d" % code
    if final.endswith("/login.aspx"): return "denied" if "denied=1" in query else "login"
    if final.startswith("/admin/") and not path.lower().startswith("/admin/"): return "admin"
    return "ok"


def main():
    roles = [("Khách vãng lai", Client()), ("Khách hàng", Client().login("khach", "123456")), ("Quản trị", Client().login("admin", "123456"))]
    total = passed = 0
    for path, expect in PAGES:
        cells = []
        for (name, c), exp in zip(roles, expect):
            got = outcome(c, path); total += 1; passed += got == exp
            cells.append(("OK  " if got == exp else "SAI ") + got.ljust(6))
        print(path.ljust(24), " | ".join(cells))
    print("\nKET QUA: %d/%d dung" % (passed, total))
    return 0 if passed == total else 1


if __name__ == "__main__":
    sys.exit(main())
