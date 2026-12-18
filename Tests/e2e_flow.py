# -*- coding: utf-8 -*-
"""
Chay tron luong mua hang (muc tieu G3 cua spec) tu dau den cuoi, ca VNPay lan COD:
  xem sach -> them gio -> dat hang -> thanh toan VNPay (cong gia lap tren may) -> email xac nhan
  -> quan tri vien xu ly 4 buoc -> khach danh gia -> diem trung binh hien o trang sach.
Can: web dang chay o http://localhost:8086, CHUA cau hinh Gmail / VNPay that (email ghi vao App_Data/Mail,
VNPay dung VnPaySimulator.aspx). Chay:  python Tests/e2e_flow.py
In ra ma don thu da tao de xoa sau (script khong tu xoa du lieu).
"""
import email, glob, html, json, os, re, sys, urllib.parse, urllib.request
from email import policy

HERE = os.path.dirname(os.path.abspath(__file__))
exec(open(os.path.join(HERE, "api_test.py"), encoding="utf-8").read().split('print("== Cong khai')[0])

MAIL_DIR = os.path.join(HERE, "..", "BookStoreWeb", "App_Data", "Mail")
steps = []


def step(name, ok, detail=""):
    steps.append(ok)
    print(("  OK   " if ok else "  SAI  ") + name + (("  - " + detail) if detail else ""))


def mails():
    out = []
    for f in sorted(glob.glob(os.path.join(MAIL_DIR, "*.eml")), key=os.path.getmtime):
        m = email.message_from_bytes(open(f, "rb").read(), policy=policy.default)
        out.append((m["To"], m["Subject"]))
    return out


def form_fields(page):
    return dict(re.findall(r'<input type="hidden" name="([^"]+)" id="[^"]*" value="([^"]*)"', page))


def post_form(client, url, fields):
    req = urllib.request.Request(url, data=urllib.parse.urlencode(fields).encode(), method="POST",
                                 headers={"Content-Type": "application/x-www-form-urlencoded"})
    with client.op.open(req) as r:
        return r.geturl(), r.read().decode("utf-8", "replace")


before_mail = len(mails())
created = []

print("== 1. Khach xem sach, them gio ==")
k = Client(); k.login("khach", "123456")
s, b = k.api("GET", "books/search?q=toan&grade=9")
book = json.loads(b)["books"]["items"][0]
step("Tim sach 'toan' lop 6", s == 200, book["title"])
k.api("DELETE", "cart/items/%d" % book["id"])
s, b = k.api("POST", "cart/items", {"bookId": book["id"], "quantity": 2})
step("Them 2 cuon vao gio", s == 200, json.loads(b).get("message", ""))

print("== 2. Dat hang + thanh toan VNPay ==")
s, b = k.api("POST", "orders", {"recipientName": "Nguyen Van Khach", "phone": "0900000002",
                                 "address": "Phuong 1, TP Cao Lanh, Dong Thap", "paymentMethod": "vnpay"})
res = json.loads(b); oid = res.get("orderId"); created.append(oid)
step("Dat don VNPay, nhan link thanh toan", s == 200 and bool(res.get("paymentUrl")), "don #%s" % oid)
_, sim = k.call("GET", res["paymentUrl"].replace(BASE, ""))
step("Cong thanh toan kiem chu ky link", "Hợp lệ" in html.unescape(sim))
fields = form_fields(sim)
btn = re.search(r'name="([^"]*btnPay)"', sim).group(1)
fields[btn] = "pay"
final_url, ret = post_form(k, BASE + res["paymentUrl"].replace(BASE, ""), fields)
step("Thanh toan thanh cong -> ve PaymentReturn.aspx", "PaymentReturn.aspx" in final_url and "thành công" in html.unescape(ret))
s, b = k.api("GET", "orders/%d" % oid)
o = json.loads(b)
step("Don da thanh toan", o["paymentStatus"] == 1, o["paymentStatusName"])
new = mails()[before_mail:]
step("Email xac nhan don gui toi khach", any(("#%d" % oid) in (subj or "") for _, subj in new), str(new[-1:] ))

print("== 3. Quan tri vien xu ly don ==")
a = Client(); a.login("admin", "123456")
for i in range(4):
    s, b = a.api("POST", "admin/orders/%d/next" % oid)
    step("Chuyen buoc %d" % (i + 1), s == 200, json.loads(b).get("status", b))
status_mails = [x for x in mails()[before_mail:] if ("Đơn #%d:" % oid) in (x[1] or "")]
step("Moi buoc deu email cho khach", len(status_mails) == 4, "%d email" % len(status_mails))

print("== 4. Khach danh gia ==")
s, _ = k.api("POST", "orders/%d/review" % oid, {"stars": 5, "content": "Sach dep, giao nhanh (e2e)"})
step("Danh gia 5 sao", s == 200)
s, _ = k.api("POST", "orders/%d/review" % oid, {"stars": 1})
step("Danh gia lan 2 bi chan", s == 400)
s, b = k.api("GET", "books/%d/reviews" % book["id"])
r = json.loads(b)
step("Trang sach co diem trung binh", r["count"] >= 1, "%.1f sao / %d danh gia" % (r["average"], r["count"]))

print("== 5. Luong COD ==")
k.api("POST", "cart/items", {"bookId": book["id"], "quantity": 1})
s, b = k.api("POST", "orders", {"recipientName": "Nguyen Van Khach", "phone": "0900000002", "address": "Phuong 1, TP Cao Lanh"})
cod = json.loads(b).get("orderId"); created.append(cod)
step("Dat don COD", s == 200 and json.loads(b).get("paymentUrl") is None, "don #%s" % cod)
for i in range(4): a.api("POST", "admin/orders/%d/next" % cod)
s, b = k.api("GET", "orders/%d" % cod)
o = json.loads(b)
step("COD giao xong -> da thanh toan", o["status"] == 4 and o["paymentStatus"] == 1, o["statusName"] + " / " + o["paymentStatusName"])

print()
print("KET QUA: %d/%d buoc dung" % (sum(steps), len(steps)))
print("Don thu da tao: " + ", ".join("#%s" % x for x in created if x))
sys.exit(0 if all(steps) else 1)
