# -*- coding: utf-8 -*-
"""
Them truyen tranh (anh bia that) vao danh muc "Truyen tranh" (ID_MN 17).

    python Database/ThemTruyenTranh.py "D:/A/ANH SGK/truyen-tranh"

Lam 4 viec:
 1. Loc anh: chi lay anh dung la bia cua tap ghi trong ten file (bo anh sai sach, trung, anh ghep / quang cao).
 2. Cat vien trang, luu thanh BookStoreWeb/uploads/iconpages/tt_<bo>_<tap>.jpg
 3. Ghi danh sach ra Database/TruyenTranh.csv
 4. Sinh khoi SQL: chen vao BOOKSTORE.sql (giua 2 dong danh dau) va ghi Database/ThemTruyenTranh.sql
    de chay rieng tren CSDL dang dung (chay lai nhieu lan khong bi trung).
"""
import csv, os, re, sys
from PIL import Image, ImageChops

HERE = os.path.dirname(os.path.abspath(__file__))
WEB_IMG = os.path.join(HERE, "..", "BookStoreWeb", "uploads", "iconpages")
SQL_MAIN = os.path.join(HERE, "BOOKSTORE.sql")
SQL_ONE = os.path.join(HERE, "ThemTruyenTranh.sql")
CSV_OUT = os.path.join(HERE, "TruyenTranh.csv")
MENU = 17
BEGIN, END = "/* >>> TRUYEN TRANH (sinh boi ThemTruyenTranh.py) */", "/* <<< TRUYEN TRANH */"

# tien to file -> (ma ngan, ten bo, tac gia, nha xuat ban, gia)
SERIES = {
    "chu-thuat-hoi-chien": ("jjk",   "Chú thuật hồi chiến",     "Gege Akutami",        "NXB Kim Đồng", 30000),
    "conan":               ("conan", "Thám tử lừng danh Conan", "Gosho Aoyama",        "NXB Kim Đồng", 25000),
    "doraemon":            ("dora",  "Doraemon",                "Fujiko F. Fujio",     "NXB Kim Đồng", 22000),
    "dragonball":          ("db",    "Dragon Ball",             "Akira Toriyama",      "NXB Kim Đồng", 25000),
    "kimetsu":             ("kny",   "Thanh gươm diệt quỷ",     "Koyoharu Gotouge",    "NXB Kim Đồng", 25000),
    "onepiece":            ("op",    "One Piece",               "Eiichiro Oda",        "NXB Kim Đồng", 25000),
    "shin":                ("shin",  "Shin – Cậu bé bút chì",   "Yoshito Usui",        "NXB Kim Đồng", 22000),
}

# Anh khong dung (da xem tung anh): sai sach, trung nhau, anh ghep / quang cao / chup ca hop
EXCLUDE = {
    "chu-thuat-hoi-chien-full", "chu-thuat-hoi-chien-tap-3", "chu-thuat-hoi-chien-tap-10",
    "chu-thuat-hoi-chien-tap-17", "chu-thuat-hoi-chien-tap-19",          # 2 anh nay la bia tap 18
    "chu-thuat-hoi-chien-tap-27", "chu-thuat-hoi-chien-tap-28",          # hop qua / bia tap 21
    "chu-thuat-hoi-chien-tap-29", "chu-thuat-hoi-chien-tap-30",          # anh ghep / sach khac
    "truyen-conan-100", "truyen-conan-tap-5",                            # anh ghep / truyen ngoai le
    "truyen-doraemon-1", "truyen-shin-1", "truyen-thandong-1",           # trung voi tap 1
    "truyen-dragonball-1", "truyen-kimetsu-1", "truyen-onepiece-105",    # khong ghi tap / hop sach
    "truyen-onepiece-tap-7", "truyen-onepiece-tap-51", "truyen-onepiece-tap-76",
    "truyen-onepiece-tap-104", "truyen-onepiece-tap-105",
    "truyen-shin-tap-9",                                                 # truyen dai ky, khong phai tap 9
    "truyen-thandong-tap-2", "truyen-thandong-tap-3", "truyen-thandong-tap-4", "truyen-thandong-tap-7",
    "truyen-trangquynh-tap-1", "truyen-trangquynh-tap-2", "truyen-trangquynh-tap-3",
    "truyen-trangquynh-tap-4", "truyen-trangquynh-tap-5",                # ca 5 anh deu la sach khac
}

# Anh dac biet: ten file khong theo mau "<bo>-tap-<so>"
SPECIAL = {
    "truyen-naruto-full":    ("naruto", 1, "Naruto – Tập 1", "Masashi Kishimoto", "NXB Kim Đồng", 25000),
    "truyen-thandong-tap-1": ("thandong", 17, "Thần đồng Đất Việt – Tập 17: Trận chiến gia tài", "Lê Linh", "Phan Thị", 20000),
}


def trim(img):
    """Cat vien trang / xam nhat quanh bia (anh goc la o vuong 280x280)."""
    rgb = img.convert("RGB")
    bg = Image.new("RGB", rgb.size, (255, 255, 255))
    diff = ImageChops.difference(rgb, bg).convert("L").point(lambda v: 255 if v > 22 else 0)
    box = diff.getbbox()
    if not box:
        return rgb
    l, t, r, b = box
    return rgb.crop((max(l - 2, 0), max(t - 2, 0), min(r + 2, rgb.width), min(b + 2, rgb.height)))


def collect(src):
    books = []
    for f in os.listdir(src):
        if not f.lower().endswith(".jpg"):
            continue
        stem = f[:-4]
        if stem in EXCLUDE:
            continue
        if stem in SPECIAL:
            code, vol, title, author, pub, price = SPECIAL[stem]
        else:
            m = re.match(r"^(?:truyen-)?(.+)-tap-(\d+)$", stem)
            if not m or m.group(1) not in SERIES:
                print("  bo qua (khong nhan ra):", f)
                continue
            code, name, author, pub, price = SERIES[m.group(1)]
            vol = int(m.group(2))
            if code == "op" and 2 <= vol <= 5:
                name, price = "One Piece Party", 30000      # 4 anh nay la bo ngoai truyen One Piece Party
            title = "%s – Tập %d" % (name, vol)
        books.append(dict(src=os.path.join(src, f), code=code, vol=vol, title=title,
                          author=author, pub=pub, price=price, image="tt_%s_%03d.jpg" % (code, vol)))
    books.sort(key=lambda b: (b["code"], b["vol"]))
    return books


def q(s):
    return "N'" + s.replace("'", "''") + "'"


def sql_block(books):
    rows = ",\n".join("(%d, %s, %s, %s, %d, '%s')" % (i, q(b["title"]), q(b["author"]), q(b["pub"]), b["price"], b["image"])
                      for i, b in enumerate(books))
    return """%s
/* Truyen tranh co anh bia that (%d cuon, nguon: TruyenTranh.csv). Chay lai nhieu lan van dung:
   sach da co (theo ten anh) thi bo qua. Ngay tao cu hon sach tham khao o tren de muc "Sach moi" van xen ke. */
DECLARE @TT TABLE (STT INT, Ten NVARCHAR(200), TacGia NVARCHAR(100), NXB NVARCHAR(100), Gia DECIMAL(18,0), Anh VARCHAR(100));
INSERT INTO @TT VALUES
%s;

DECLARE @base BIGINT = (SELECT ISNULL(MAX(ID_P), 0) FROM PageItems);
INSERT INTO PageItems (ID_P, ID_MN, Title, Sumary, Contents, Image, Author, Publisher, Price, Stock, OrderKey, CreaDate, ModiDate, Hide)
SELECT  @base + ROW_NUMBER() OVER (ORDER BY t.STT), %d, t.Ten,
        N'Truyện tranh “' + t.Ten + N'” – tác giả ' + t.TacGia + N', ' + t.NXB + N' phát hành, khổ 11,3 x 17,6 cm.',
        N'<p><strong>' + t.Ten + N'</strong></p><p>Tác giả: ' + t.TacGia + N'. Nhà xuất bản: ' + t.NXB + N'.</p>',
        t.Anh, t.TacGia, t.NXB, t.Gia,
        15 + (t.STT * 37) %% 90,
        (t.STT * 53) %% 400,
        DATEADD(DAY, -(2 + t.STT %% 60), CAST(GETDATE() AS SMALLDATETIME)),
        NULL, 0
FROM @TT t
WHERE NOT EXISTS (SELECT 1 FROM PageItems p WHERE p.Image = t.Anh);
GO
%s""" % (BEGIN, len(books), rows, MENU, END)


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else r"D:\A\ANH SGK\truyen-tranh"
    books = collect(src)
    os.makedirs(WEB_IMG, exist_ok=True)
    for b in books:
        trim(Image.open(b["src"])).save(os.path.join(WEB_IMG, b["image"]), "JPEG", quality=90)

    with open(CSV_OUT, "w", encoding="utf-8-sig", newline="") as fh:
        w = csv.writer(fh)
        w.writerow(["TenSach", "TacGia", "NXB", "Gia", "Anh", "AnhGoc"])
        for b in books:
            w.writerow([b["title"], b["author"], b["pub"], b["price"], b["image"], os.path.basename(b["src"])])

    block = sql_block(books)
    with open(SQL_ONE, "w", encoding="utf-8-sig") as fh:
        fh.write("USE BOOKSTORE;\nGO\n" + block + "\n")

    main_sql = open(SQL_MAIN, encoding="utf-8-sig").read()
    if BEGIN in main_sql:
        main_sql = main_sql[:main_sql.index(BEGIN)] + block + main_sql[main_sql.index(END) + len(END):]
    else:   # lan dau: chen truoc bang dem so dong cuoi file
        anchor = "SELECT 'Accounts' AS Bang"
        main_sql = main_sql.replace(anchor, block + "\n\n" + anchor, 1)
    with open(SQL_MAIN, "w", encoding="utf-8-sig") as fh:
        fh.write(main_sql)

    by = {}
    for b in books:
        by[b["title"].split(" – Tập")[0]] = by.get(b["title"].split(" – Tập")[0], 0) + 1
    print("Da them %d cuon:" % len(books), ", ".join("%s %d" % kv for kv in sorted(by.items())))


if __name__ == "__main__":
    main()
