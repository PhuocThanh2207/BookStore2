# -*- coding: utf-8 -*-
"""
Doi BAO_CAO.md -> BAO_CAO.html -> BAO_CAO.pdf (kho A4, dung Edge chay an de in PDF).
Sua noi dung trong BAO_CAO.md roi chay lai:  python BaoCao/xuat_bao_cao.py
"""
import os, re, subprocess
import markdown

HERE = os.path.dirname(os.path.abspath(__file__))
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"

CSS = """
@page { size: A4; margin: 18mm 16mm 18mm 18mm; }
body { font-family: "Times New Roman", serif; font-size: 13pt; line-height: 1.5; color: #111; max-width: 820px; margin: 24px auto; }
h1 { font-size: 20pt; text-align: center; margin: 0 0 6pt; }
h2 { font-size: 16pt; margin: 22pt 0 8pt; border-bottom: 1.5pt solid #14794F; padding-bottom: 3pt; color: #0B4F33; page-break-after: avoid; }
h3 { font-size: 13.5pt; margin: 14pt 0 6pt; color: #14794F; page-break-after: avoid; }
p, li { text-align: justify; }
table { border-collapse: collapse; width: 99.6%; margin: 8pt 0 12pt; font-size: 11pt; page-break-inside: auto; }
tr { page-break-inside: avoid; }
th, td { border: 0.75pt solid #999; padding: 4pt 6pt; vertical-align: top; text-align: left; }
th { background: #E6F4EC; }
code { font-family: Consolas, monospace; font-size: 10.5pt; background: #F4F1EA; padding: 0 2pt; }
pre { background: #F7F5EF; border: 0.75pt solid #D9D2C2; padding: 8pt; font-size: 9pt; line-height: 1.35; white-space: pre-wrap; word-break: break-word; page-break-inside: avoid; }
pre code { background: none; padding: 0; }
blockquote { border-left: 3pt solid #FFC23D; background: #FFF8E6; margin: 8pt 0; padding: 6pt 10pt; font-style: italic; }
figure { margin: 10pt 0 14pt; text-align: center; page-break-inside: avoid; }
figure img { max-width: 100%; border: 0.75pt solid #CCC; }
figcaption { font-size: 11pt; font-style: italic; color: #333; margin-top: 4pt; }
hr { border: 0; page-break-after: always; }
@media print { body { max-width: none; margin: 0; } }
@media screen { hr { border-top: 1px dashed #bbb; margin: 28px 0; } }
"""


def main():
    md = open(os.path.join(HERE, "BAO_CAO.md"), encoding="utf-8").read()
    body = markdown.markdown(md, extensions=["tables", "fenced_code"])
    # <p><img alt="..."></p>  ->  <figure> + chu thich (danh so hinh 5.x cho anh chup)
    n = [0]

    def fig(m):
        alt, src = m.group(1), m.group(2)
        cap = alt
        if src.startswith("anh/"):          # anh chup man hinh: danh so Hinh 5.x
            n[0] += 1
            cap = "Hình 5.%d – %s" % (n[0], alt)
        return '<figure><img src="%s" alt="%s"/><figcaption>%s</figcaption></figure>' % (src, alt, cap)

    body = re.sub(r'<p><img alt="([^"]*)" src="([^"]+)" ?/?></p>', fig, body)
    html = ('<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><title>Báo cáo đồ án – Nhà Sách SGK</title>'
            '<style>' + CSS + '</style></head><body>' + body + '</body></html>')
    out_html = os.path.join(HERE, "BAO_CAO.html")
    open(out_html, "w", encoding="utf-8").write(html)
    out_pdf = os.path.join(HERE, "BAO_CAO.pdf")
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--no-pdf-header-footer",
                    "--print-to-pdf=" + out_pdf, "file:///" + out_html.replace("\\", "/")],
                   check=False, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    print("Da tao:", out_html)
    print("Da tao:", out_pdf, "(%d KB)" % (os.path.getsize(out_pdf) // 1024) if os.path.exists(out_pdf) else "(LOI: khong tao duoc PDF)")


if __name__ == "__main__":
    main()
