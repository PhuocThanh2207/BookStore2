# -*- coding: utf-8 -*-
"""
Ve anh bia cho SACH THAM KHAO (truyen tranh, truyen co tich, sach giai bai tap).
Danh sach sach: SachThamKhao.csv (cung file dung de nap CSDL).
Bia tu ve hoan toan bang Pillow, khong dung anh cua ai.
Chay:  python TaoBiaThamKhao.py
Ra:    ../BookStoreWeb/uploads/iconpages/tk_*.jpg  (300 x 400)
"""
import csv, math, os, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "BookStoreWeb", "uploads", "iconpages")
FONTS = "C:/Windows/Fonts/"
S = 2                       # ve gap doi roi thu nho -> net muot
W, H = 300 * S, 400 * S


def font(name, size):
    return ImageFont.truetype(FONTS + name, size * S)


def hex2rgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def wrap(draw, text, fnt, max_w):
    """Ngat dong theo do rong thuc te cua chu."""
    lines, cur = [], ""
    for word in text.split():
        test = (cur + " " + word).strip()
        if draw.textlength(test, font=fnt) <= max_w:
            cur = test
        else:
            if cur:
                lines.append(cur)
            cur = word
    if cur:
        lines.append(cur)
    return lines


def text_block(draw, lines, fnt, cx, top, fill, stroke=0, stroke_fill=None, gap=1.12):
    y = top
    for ln in lines:
        w = draw.textlength(ln, font=fnt)
        draw.text((cx - w / 2, y), ln, font=fnt, fill=fill, stroke_width=stroke, stroke_fill=stroke_fill)
        y += fnt.size * gap
    return y


def fit_title(draw, title, face, start, min_size, max_w, max_lines):
    size = start
    while size >= min_size:
        f = font(face, size)
        lines = wrap(draw, title, f, max_w)
        if len(lines) <= max_lines:
            return f, lines
        size -= 2
    f = font(face, min_size)
    return f, wrap(draw, title, f, max_w)


def gradient(img, top, bottom):
    d = ImageDraw.Draw(img)
    for y in range(H):
        d.line([(0, y), (W, y)], fill=mix(top, bottom, y / H))


# ---------------------------------------------------------------- TRUYEN TRANH
def comic(title, sub, color, seed):
    rnd = random.Random(seed)
    base = hex2rgb(color)
    img = Image.new("RGB", (W, H), base)
    d = ImageDraw.Draw(img)
    # tia sang toa ra tu goc tren
    cx, cy = W * 0.7, H * 0.28
    light = mix(base, (255, 255, 255), 0.22)
    for k in range(18):
        a1 = k * 2 * math.pi / 18
        a2 = a1 + math.pi / 18
        d.polygon([(cx, cy), (cx + 900 * S * math.cos(a1), cy + 900 * S * math.sin(a1)),
                   (cx + 900 * S * math.cos(a2), cy + 900 * S * math.sin(a2))], fill=light)
    # cham halftone o nua duoi
    dark = mix(base, (0, 0, 0), 0.18)
    for y in range(int(H * 0.55), H, 14 * S):
        for x in range(0, W, 14 * S):
            r = max(0.5, (y - H * 0.55) / (H * 0.45) * 4 * S)
            d.ellipse([x - r, y - r, x + r, y + r], fill=dark)
    # khung tranh 3 o
    ink = (25, 25, 30)
    panels = [(18, 150, 150, 300), (158, 150, 282, 230), (158, 238, 282, 300)]
    for (x1, y1, x2, y2) in panels:
        d.rectangle([x1 * S, y1 * S, x2 * S, y2 * S], fill=(255, 252, 240), outline=ink, width=4 * S)
    # ve hinh don gian trong o tranh: mat troi, nui, ngoi nha, nhan vat que
    d.ellipse([40 * S, 175 * S, 80 * S, 215 * S], fill=hex2rgb("#FFC23D"), outline=ink, width=3 * S)
    d.polygon([(18 * S, 300 * S), (70 * S, 225 * S), (120 * S, 300 * S)], fill=mix(base, (255, 255, 255), .45), outline=ink)
    d.polygon([(80 * S, 300 * S), (125 * S, 240 * S), (150 * S, 300 * S)], fill=mix(base, (0, 0, 0), .1), outline=ink)
    # nhan vat
    hx, hy = 220 * S, 190 * S
    d.ellipse([hx - 18 * S, hy - 18 * S, hx + 18 * S, hy + 18 * S], fill=(255, 224, 189), outline=ink, width=3 * S)
    d.ellipse([hx - 8 * S, hy - 4 * S, hx - 3 * S, hy + 1 * S], fill=ink)
    d.ellipse([hx + 3 * S, hy - 4 * S, hx + 8 * S, hy + 1 * S], fill=ink)
    d.arc([hx - 8 * S, hy, hx + 8 * S, hy + 10 * S], 20, 160, fill=ink, width=2 * S)
    d.pieslice([hx - 20 * S, hy - 26 * S, hx + 20 * S, hy - 2 * S], 180, 360, fill=ink)
    # o thu 3: chu "BUM!"
    fb = font("impact.ttf", 26)
    d.text((176 * S, 250 * S), "BÙM!", font=fb, fill=hex2rgb("#C2410C"), stroke_width=2 * S, stroke_fill=ink)
    # bong bong loi thoai
    d.ellipse([150 * S, 112 * S, 270 * S, 152 * S], fill=(255, 255, 255), outline=ink, width=3 * S)
    d.polygon([(190 * S, 148 * S), (205 * S, 170 * S), (205 * S, 148 * S)], fill=(255, 255, 255))
    d.line([(190 * S, 148 * S), (205 * S, 170 * S), (207 * S, 150 * S)], fill=ink, width=3 * S)
    fq = font("segoeuib.ttf", 13)
    q = sub or "Hay quá!"
    d.text((210 * S - d.textlength(q, font=fq) / 2, 122 * S), q, font=fq, fill=ink)
    # dai nhan "TRUYEN TRANH"
    d.rectangle([0, 18 * S, 150 * S, 46 * S], fill=ink)
    d.text((14 * S, 22 * S), "TRUYỆN TRANH", font=font("seguibl.ttf", 15), fill=hex2rgb("#FFC23D"))
    # ten truyen: "Bo truyen: Ten tap" -> ten bo chu nho, ten tap chu lon
    series, _, main = title.rpartition(":")
    top = 54 * S
    if series:
        fs = font("segoeuib.ttf", 12)
        d.text((18 * S, top), series.strip(), font=fs, fill=(255, 255, 255), stroke_width=2 * S, stroke_fill=ink)
        top += 20 * S
    ft, lines = fit_title(d, main.strip().upper(), "seguibl.ttf", 30, 15, 268 * S, 1)
    text_block(d, lines, ft, W / 2, top, (255, 255, 255), stroke=4 * S, stroke_fill=ink, gap=1.05)
    # chan bia
    d.rectangle([0, 318 * S, W, H], fill=ink)
    d.text((W / 2 - d.textlength("Nhà Sách SGK tuyển chọn", font=font("segoeuib.ttf", 13)) / 2, 360 * S),
           "Nhà Sách SGK tuyển chọn", font=font("segoeuib.ttf", 13), fill=(255, 255, 255))
    for k in range(5):
        x = 70 * S + k * 36 * S
        d.ellipse([x, 334 * S, x + 14 * S, 348 * S], fill=hex2rgb("#FFC23D") if k % 2 == 0 else color)
    return img


# ---------------------------------------------------------------- CO TICH
def fairy(title, sub, color, seed):
    rnd = random.Random(seed)
    base = hex2rgb(color)
    img = Image.new("RGB", (W, H))
    gradient(img, mix(base, (0, 0, 0), .35), mix(base, (255, 255, 255), .15))
    d = ImageDraw.Draw(img)
    gold = hex2rgb("#F2C94C")
    cream = (255, 248, 230)
    # sao
    for _ in range(40):
        x, y = rnd.randint(20, 280) * S, rnd.randint(20, 220) * S
        r = rnd.choice([1, 1, 1.5, 2]) * S
        d.ellipse([x - r, y - r, x + r, y + r], fill=cream)
    # trang
    glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    gd.ellipse([190 * S, 120 * S, 270 * S, 200 * S], fill=(255, 240, 200, 110))
    glow = glow.filter(ImageFilter.GaussianBlur(14 * S))
    img.paste(glow, (0, 0), glow)
    d = ImageDraw.Draw(img)
    d.ellipse([205 * S, 135 * S, 255 * S, 185 * S], fill=(255, 244, 214))
    # doi nui va cay
    hill1 = mix(base, (0, 0, 0), .55)
    hill2 = mix(base, (0, 0, 0), .7)
    d.pieslice([-80 * S, 250 * S, 220 * S, 470 * S], 180, 360, fill=hill1)
    d.pieslice([100 * S, 270 * S, 420 * S, 490 * S], 180, 360, fill=hill2)
    # cay
    tx, ty = 70 * S, 210 * S
    d.rectangle([tx - 5 * S, ty, tx + 5 * S, ty + 75 * S], fill=(60, 40, 30))
    for (dx, dy, r) in [(0, -10, 34), (-26, 10, 24), (26, 10, 24), (0, 18, 26)]:
        d.ellipse([tx + (dx - r) * S, ty + (dy - r) * S, tx + (dx + r) * S, ty + (dy + r) * S], fill=mix(hill1, (40, 120, 70), .6))
    for (dx, dy) in [(-18, 0), (10, -14), (20, 16), (-6, 22)]:
        d.ellipse([tx + (dx - 4) * S, ty + (dy - 4) * S, tx + (dx + 4) * S, ty + (dy + 4) * S], fill=gold)
    # ngoi nha mai tranh
    hx, hy = 175 * S, 262 * S
    d.rectangle([hx, hy, hx + 50 * S, hy + 30 * S], fill=(110, 80, 50))
    d.polygon([(hx - 10 * S, hy), (hx + 25 * S, hy - 26 * S), (hx + 60 * S, hy)], fill=(170, 130, 70))
    d.rectangle([hx + 20 * S, hy + 10 * S, hx + 32 * S, hy + 30 * S], fill=(255, 214, 120))
    # khung vien vang doi
    d.rectangle([10 * S, 10 * S, W - 10 * S, H - 10 * S], outline=gold, width=3 * S)
    d.rectangle([16 * S, 16 * S, W - 16 * S, H - 16 * S], outline=gold, width=1 * S)
    for (x, y) in [(10, 10), (290, 10), (10, 390), (290, 390)]:
        d.ellipse([(x - 6) * S, (y - 6) * S, (x + 6) * S, (y + 6) * S], fill=gold)
    # nhan
    fl = font("cambriab.ttf", 11)
    label = "TRUYỆN CỔ TÍCH VIỆT NAM"
    d.text((W / 2 - d.textlength(label, font=fl) / 2, 30 * S), label, font=fl, fill=gold)
    d.line([(80 * S, 50 * S), (220 * S, 50 * S)], fill=gold, width=1 * S)
    # ten truyen
    ft, lines = fit_title(d, title, "cambriab.ttf", 34, 20, 250 * S, 3)
    text_block(d, lines, ft, W / 2, 60 * S, cream, stroke=2 * S, stroke_fill=mix(base, (0, 0, 0), .5), gap=1.15)
    # dai duoi
    d.rectangle([16 * S, 330 * S, W - 16 * S, H - 16 * S], fill=mix(base, (0, 0, 0), .6))
    fs = font("cambriai.ttf", 13)
    t = sub or "Kể cho bé nghe"
    d.text((W / 2 - d.textlength(t, font=fs) / 2, 346 * S), t, font=fs, fill=cream)
    return img


# ---------------------------------------------------------------- GIAI BAI TAP
def workbook(title, sub, color, seed):
    base = hex2rgb(color)
    paper = (255, 251, 242)
    img = Image.new("RGB", (W, H), paper)
    d = ImageDraw.Draw(img)
    # giay o li
    grid = mix(paper, base, .12)
    for x in range(0, W, 16 * S):
        d.line([(x, 0), (x, H)], fill=grid, width=1)
    for y in range(0, H, 16 * S):
        d.line([(0, y), (W, y)], fill=grid, width=1)
    d.line([(40 * S, 0), (40 * S, H)], fill=mix(paper, (220, 60, 60), .5), width=2 * S)   # le do
    # dai mau tren
    d.rectangle([0, 0, W, 120 * S], fill=base)
    d.polygon([(0, 120 * S), (W, 120 * S), (W, 140 * S)], fill=base)
    fl = font("seguibl.ttf", 24)
    d.text((22 * S, 22 * S), "GIẢI BÀI TẬP", font=fl, fill=(255, 255, 255))
    fs = font("segoeuib.ttf", 12)
    d.text((24 * S, 60 * S), "Đầy đủ lời giải · Bám sát SGK", font=fs, fill=mix(base, (255, 255, 255), .75))
    # vong tron so lop
    grade = "".join(ch for ch in title if ch.isdigit()) or "?"
    cx, cy, r = 232 * S, 150 * S, 44 * S
    d.ellipse([cx - r - 4 * S, cy - r - 4 * S, cx + r + 4 * S, cy + r + 4 * S], fill=(255, 255, 255))
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=hex2rgb("#FFC23D"))
    fg = font("seguibl.ttf", 40 if len(grade) == 1 else 32)
    d.text((cx - d.textlength(grade, font=fg) / 2, cy - fg.size * .62), grade, font=fg, fill=(42, 36, 22))
    fsm = font("segoeuib.ttf", 10)
    d.text((cx - d.textlength("LỚP", font=fsm) / 2, cy + 18 * S), "LỚP", font=fsm, fill=(42, 36, 22))
    # ten mon
    subject = title.replace("Giải bài tập", "").strip()
    ft, lines = fit_title(d, subject, "seguibl.ttf", 30, 18, 170 * S, 3)
    text_block(d, lines, ft, 120 * S, 205 * S, mix(base, (0, 0, 0), .35), gap=1.08)
    # but chi
    px, py = 60 * S, 330 * S
    d.polygon([(px, py), (px + 150 * S, py - 40 * S), (px + 156 * S, py - 26 * S), (px + 6 * S, py + 14 * S)], fill=hex2rgb("#FFC23D"))
    d.polygon([(px, py), (px + 6 * S, py + 14 * S), (px - 14 * S, py + 12 * S)], fill=(240, 210, 170))
    d.polygon([(px - 14 * S, py + 12 * S), (px - 6 * S, py + 6 * S), (px - 4 * S, py + 13 * S)], fill=(50, 50, 50))
    d.polygon([(px + 150 * S, py - 40 * S), (px + 166 * S, py - 44 * S), (px + 172 * S, py - 30 * S), (px + 156 * S, py - 26 * S)], fill=(240, 130, 140))
    # dau tick
    d.line([(222 * S, 320 * S), (234 * S, 334 * S), (262 * S, 300 * S)], fill=hex2rgb("#14794F"), width=7 * S, joint="curve")
    # chan bia
    d.rectangle([0, 368 * S, W, H], fill=mix(base, (0, 0, 0), .25))
    t = sub or "Nhà Sách SGK tuyển chọn"
    fb = font("segoeuib.ttf", 12)
    d.text((W / 2 - d.textlength(t, font=fb) / 2, 376 * S), t, font=fb, fill=(255, 255, 255))
    return img


DRAW = {"tranh": comic, "cotich": fairy, "giai": workbook}

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    with open(os.path.join(HERE, "SachThamKhao.csv"), encoding="utf-8-sig") as f:
        rows = list(csv.DictReader(f))
    for i, r in enumerate(rows):
        img = DRAW[r["Loai"]](r["TenSach"], r["PhuDe"], r["Mau"], i)
        img = img.resize((300, 400), Image.LANCZOS)
        img.save(os.path.join(OUT, r["Anh"]), "JPEG", quality=88, optimize=True)
    print("Da ve", len(rows), "bia vao", os.path.normpath(OUT))
