# -*- coding: utf-8 -*-
"""
Kiem thu chuc nang moi (28 phep thu): huy don 2 buoc, xac nhan chuyen khoan QR, sach yeu thich, phan quyen theo menu.
CHI CHAY TREN CSDL THU: script tao 4 don va tai khoan nhan vien nv_demo, khong tu xoa.
Web o http://localhost:8086 phai dang noi toi dung CSDL ghi trong bien TEST_DB. PowerShell:
    $env:TEST_DB = "TEN_CSDL_THU"; python Tests/tinh_nang_moi_test.py
"""
import os, sys, subprocess
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "api_test.py"), encoding="utf-8").read().split('print("== Cong khai')[0])
DB = os.environ.get("TEST_DB", "")
if not DB: sys.exit("Dat bien moi truong TEST_DB = ten CSDL thu.")
def sql(q): subprocess.run(["sqlcmd","-S",".","-E","-C","-b","-I","-d",DB,"-Q",q],check=True,capture_output=True)
def J(r): return json.loads(r[1])
k=Client(); k.login("khach","123456"); a=Client(); a.login("admin","123456")
BOOK=36
stock=lambda: J(k.api("GET","books/%d"%BOOK))["stock"]
def order(method="cod"):
    k.api("POST","cart/items",{"bookId":BOOK,"quantity":1})
    return J(k.api("POST","orders",{"recipientName":"Nguyen Van Khach","phone":"0900000002","address":"Phuong 1, TP Cao Lanh","paymentMethod":method}))["orderId"]
def press(c,path,button):
    p=html.unescape(c.call("GET",path)[1]); raw=c.call("GET",path)[1]
    f={n:html.unescape(v) for n,v in re.findall(r'<input type="hidden" name="([^"]+)" id="[^"]*" value="([^"]*)"',raw)}
    m=re.search(r'name="([^"]*%s)"'%button,raw)
    if not m: return None
    f[m.group(1)]="x"
    r=urllib.request.Request(BASE+path,data=urllib.parse.urlencode(f).encode(),headers={"Content-Type":"application/x-www-form-urlencoded"})
    return html.unescape(c.op.open(r).read().decode("utf-8"))
print("== Huy don 2 buoc ==")
s0=stock(); o=order(); s1=stock()
check("Dat hang tru kho", s1, s0-1)
check("Huy khong ly do -> 400", k.api("POST","orders/%d/cancel"%o,{"reason":""})[0],400)
check("Gui yeu cau huy", k.api("POST","orders/%d/cancel"%o,{"reason":"Dat nham"})[0],200)
check("Chua duyet thi chua hoan kho", stock(), s1)
check("Gui yeu cau lan 2 -> 400", k.api("POST","orders/%d/cancel"%o,{"reason":"Dat nham"})[0],400)
check("Dang cho duyet: khong chuyen buoc -> 400", a.api("POST","admin/orders/%d/next"%o)[0],400)
check("Khach goi API duyet huy -> 403", k.api("POST","admin/orders/%d/approve-cancel"%o)[0],403)
check("Tu choi huy", a.api("POST","admin/orders/%d/reject-cancel"%o)[0],200)
check("Tu choi xong xu ly tiep duoc", a.api("POST","admin/orders/%d/next"%o)[0],200)
o2=order(); s2=stock(); k.api("POST","orders/%d/cancel"%o2,{"reason":"Dat nham"})
check("Duyet huy", a.api("POST","admin/orders/%d/approve-cancel"%o2)[0],200)
check("Don thanh Da huy", J(k.api("GET","orders/%d"%o2))["status"],5)
check("Duyet xong hoan kho", stock(), s2+1)
o3=order(); k.api("POST","orders/%d/cancel"%o3,{"reason":"Dat nham"}); press(k,"/OrderDetail.aspx?id=%d"%o3,"btnWithdrawCancel")
check("Khach rut lai yeu cau huy", a.api("POST","admin/orders/%d/next"%o3)[0],200)
print("== Chuyen khoan QR ==")
o4=order("vnpay"); page=html.unescape(k.call("GET","/TransferPay.aspx?id=%d"%o4)[1])
check("Trang QR co ma don", ("DH%06d"%o4) in page, True)
check("Chua tra tien: khong xu ly don -> 400", a.api("POST","admin/orders/%d/next"%o4)[0],400)
press(a,"/admin/OrderDetail.aspx?id=%d"%o4,"btnPaid")
check("Quan tri xac nhan -> da thanh toan", J(k.api("GET","orders/%d"%o4))["paymentStatus"],1)
check("Trang QR bao thanh cong", "thanh toán thành công" in html.unescape(k.call("GET","/TransferPay.aspx?id=%d"%o4)[1]), True)
check("Khong con nut xac nhan lan 2", press(a,"/admin/OrderDetail.aspx?id=%d"%o4,"btnPaid"), None)
print("== Sach yeu thich ==")
k.api("DELETE","wishlist/%d"%BOOK)
check("Luu yeu thich", J(k.api("POST","wishlist/%d"%BOOK)).get("saved"), True)
check("Co trong trang yeu thich", "ViewBook.aspx?id=%d"%BOOK in k.call("GET","/Wishlist.aspx")[1], True)
check("Bo yeu thich", k.api("DELETE","wishlist/%d"%BOOK)[0],200)
check("Khach vang lai luu -> 401", Client().api("POST","wishlist/%d"%BOOK)[0],401)
print("== Phan quyen theo menu ==")
sql("DELETE FROM AccountMenuPermissions WHERE Username='nv_demo'; IF NOT EXISTS(SELECT 1 FROM Accounts WHERE Username='nv_demo') INSERT INTO Accounts(Username,Password,Fullname,Permission,Email,Lock,Phone,Address) SELECT 'nv_demo',Password,N'Nhân viên bán hàng',1,'nv_demo@sgk.vn',0,'0900000009',N'Cao Lãnh' FROM Accounts WHERE Username='admin'; UPDATE Accounts SET Lock=0 WHERE Username='nv_demo'; INSERT INTO AccountMenuPermissions(Username,MenuCode,GrantedBy) VALUES('nv_demo','orders','admin'),('nv_demo','chat','admin')")
n=Client(); n.login("nv_demo","123456")
where=lambda p:(lambda r:urllib.parse.urlparse(r.geturl()).path)(n.op.open(BASE+p))
check("Vao duoc menu Don hang", where("/admin/Orders.aspx"), "/admin/Orders.aspx")
check("Go URL Sach bi chan", where("/admin/Books.aspx")!="/admin/Books.aspx", True)
nav=n.call("GET","/admin/Orders.aspx")[1]
check("Menu trai an muc khong co quyen", "admin/Books.aspx" not in nav and "admin/Chat.aspx" in nav, True)
check("API thong ke -> 403", n.api("GET","admin/dashboard")[0],403)
sql("DELETE FROM AccountMenuPermissions WHERE Username='nv_demo'")
check("Thu hoi het quyen -> NoAccess, khong can dang nhap lai", where("/admin/Orders.aspx"), "/admin/NoAccess.aspx")
sql("UPDATE Accounts SET Lock=1 WHERE Username='nv_demo'")
check("Khoa tai khoan -> bi dang xuat ngay", where("/admin/Orders.aspx"), "/Login.aspx")
sql("UPDATE Accounts SET Lock=0 WHERE Username='nv_demo'")
print("\nKET QUA: %d/%d dung"%(sum(results),len(results)), "don", o,o2,o3,o4)
sys.exit(0 if all(results) else 1)
