# (Luu file nay dang UTF-8 CO BOM: PowerShell 5.1 doc file khong BOM theo ANSI -> hong chu tieng Viet.)
# Chup anh giao dien cho bao cao (muc 5 cua bao cao) bang Edge chay an (headless) + DevTools Protocol.
# Can: web dang chay o http://localhost:8086 (du lieu mau). Chay:
#   powershell -ExecutionPolicy Bypass -File Tests\chup_anh.ps1
# Anh luu vao BaoCao\anh\*.png. Script co dat 1 don VNPay thu (de chup cong thanh toan + trang ket qua)
# va them sach vao gio khach "khach" - in ra ma don de xoa sau.
param(
    [string]$Base = "http://localhost:8086",
    [string]$Edge = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$out = Join-Path $root "BaoCao\anh"
New-Item -ItemType Directory -Force $out | Out-Null
$profileDir = Join-Path $env:TEMP ("edge-chup-" + [guid]::NewGuid().ToString("N"))
$port = 9333

$proc = Start-Process -FilePath $Edge -PassThru -ArgumentList @(
    "--headless=new", "--remote-debugging-port=$port", "--user-data-dir=`"$profileDir`"",
    "--window-size=1366,900", "--hide-scrollbars", "--no-first-run", "--lang=vi", "about:blank")
try {
    $ws = $null
    for ($i = 0; $i -lt 40 -and -not $ws; $i++) {
        Start-Sleep -Milliseconds 250
        try {
            $targets = Invoke-RestMethod "http://127.0.0.1:$port/json/list"
            $page = $targets | Where-Object { $_.type -eq "page" } | Select-Object -First 1
            if ($page) { $ws = $page.webSocketDebuggerUrl }
        } catch { }
    }
    if (-not $ws) { throw "Khong ket noi duoc Edge DevTools." }

    $client = New-Object System.Net.WebSockets.ClientWebSocket
    $client.Options.SetBuffer(65536, 65536)
    $client.ConnectAsync([Uri]$ws, [Threading.CancellationToken]::None).Wait()
    $script:msgId = 0

    function Send-Cdp([string]$method, [string]$paramsJson = "{}") {
        $script:msgId++
        $id = $script:msgId
        $payload = '{"id":' + $id + ',"method":"' + $method + '","params":' + $paramsJson + '}'
        $bytes = [Text.Encoding]::UTF8.GetBytes($payload)
        $client.SendAsync([ArraySegment[byte]]::new($bytes), [Net.WebSockets.WebSocketMessageType]::Text, $true, [Threading.CancellationToken]::None).Wait()
        $buf = New-Object byte[] 65536
        while ($true) {
            $ms = New-Object IO.MemoryStream
            do {
                $r = $client.ReceiveAsync([ArraySegment[byte]]::new($buf), [Threading.CancellationToken]::None).Result
                $ms.Write($buf, 0, $r.Count)
            } while (-not $r.EndOfMessage)
            $text = [Text.Encoding]::UTF8.GetString($ms.ToArray())
            if ($text.StartsWith('{"id":' + $id + ',')) { return $text }
        }
    }

    function Js([string]$code) {
        $json = ($code | ConvertTo-Json -Compress)
        $res = Send-Cdp "Runtime.evaluate" ('{"expression":' + $json + ',"awaitPromise":true,"returnByValue":true}')
        if ($res -match '"exceptionDetails"') { Write-Warning ("JS loi: " + $code.Substring(0, [Math]::Min(80, $code.Length))) }
        return $res
    }

    function Size([int]$w, [int]$h, [bool]$mobile = $false) {
        $m = if ($mobile) { "true" } else { "false" }
        Send-Cdp "Emulation.setDeviceMetricsOverride" ('{"width":' + $w + ',"height":' + $h + ',"deviceScaleFactor":1,"mobile":' + $m + '}') | Out-Null
    }

    function Go([string]$path, [int]$waitMs = 2200) {
        Send-Cdp "Page.navigate" ('{"url":"' + $Base + $path + '"}') | Out-Null
        Start-Sleep -Milliseconds $waitMs
    }

    function Shot([string]$name, [bool]$full = $false) {
        $clip = ""
        if ($full) {
            $res = Js "JSON.stringify([document.documentElement.scrollWidth, Math.min(document.documentElement.scrollHeight, 3200)])"
            if ($res -match '\[(\d+),(\d+)\]') { $clip = ',"captureBeyondViewport":true,"clip":{"x":0,"y":0,"width":' + $Matches[1] + ',"height":' + $Matches[2] + ',"scale":1}' }
        }
        $res = Send-Cdp "Page.captureScreenshot" ('{"format":"png"' + $clip + '}')
        if ($res -match '"data":"([^"]+)"') {
            [IO.File]::WriteAllBytes((Join-Path $out ($name + ".png")), [Convert]::FromBase64String($Matches[1]))
            Write-Host ("  da chup " + $name)
        } else { Write-Warning ("Khong chup duoc " + $name) }
    }

    function Login([string]$user) {
        Go "/Login.aspx" 1500
        Js "var f=s=>[...document.querySelectorAll('input')].find(x=>x.id.endsWith(s)); f('txtUser').value='$user'; f('txtPass').value='123456'; f('btnLogin').click(); 1" | Out-Null
        Start-Sleep -Milliseconds 2500
    }

    # Dang xuat = xoa cookie phien (on dinh hon bam nut trong menu tha xuong)
    function Logout() {
        Send-Cdp "Network.clearBrowserCookies" | Out-Null
        Start-Sleep -Milliseconds 300
    }

    Send-Cdp "Page.enable" | Out-Null
    Send-Cdp "Network.enable" | Out-Null
    Size 1366 900

    Write-Host "== Khach vang lai =="
    Go "/" 3500;                                  Shot "01-trang-chu"
    Js "document.getElementById('bo-sach').scrollIntoView(); 1" | Out-Null; Start-Sleep -Milliseconds 800; Shot "02-bo-sach-theo-lop"
    Js "document.getElementById('sach-moi').scrollIntoView(); 1" | Out-Null; Start-Sleep -Milliseconds 800; Shot "03-sach-moi"
    Go "/BookLists.aspx?id=9";                    Shot "04-danh-sach-lop-6"
    Go "/ViewBook.aspx?id=35";                    Shot "05-chi-tiet-sach" $true
    Go "/Search.aspx?q=toan&lop=2&tu=12000&den=15000"; Shot "06-tim-kiem-loc-gia"
    Go "/" 2500
    Js "document.getElementById('mascotBtn').click(); var i=document.getElementById('chatwInput'); i.value='Sách lớp 6 bao nhiêu tiền?'; document.getElementById('chatwSend').click(); 1" | Out-Null
    Start-Sleep -Milliseconds 1500
    Js "var i=document.getElementById('chatwInput'); i.value='có truyện Thạch Sanh không'; document.getElementById('chatwSend').click(); 1" | Out-Null
    Start-Sleep -Milliseconds 1500;               Shot "07-chatbot-cu-bong"
    Go "/Register.aspx";                          Shot "08-dang-ky"

    Write-Host "== Khach hang =="
    Login "khach"
    Js "fetch('/api/cart/items',{method:'POST',headers:{'Content-Type':'application/json','X-Requested-With':'XMLHttpRequest'},body:JSON.stringify({bookId:35,quantity:2})}).then(()=>fetch('/api/cart/items',{method:'POST',headers:{'Content-Type':'application/json','X-Requested-With':'XMLHttpRequest'},body:JSON.stringify({bookId:126,quantity:1})})).then(()=>1)" | Out-Null
    Go "/Cart.aspx";                              Shot "09-gio-hang"
    Go "/Checkout.aspx"
    Js "[...document.querySelectorAll('input')].find(x=>x.id.endsWith('rbVnPay')).checked=true; 1" | Out-Null
    Shot "10-dat-hang"
    Js "[...document.querySelectorAll('input')].find(x=>x.id.endsWith('btnPlace')).click(); 1" | Out-Null
    Start-Sleep -Milliseconds 3000;               Shot "11-cong-thanh-toan-gia-lap"
    Js "[...document.querySelectorAll('input[type=submit]')][0].click(); 1" | Out-Null
    Start-Sleep -Milliseconds 3000;               Shot "12-thanh-toan-thanh-cong"
    Go "/Orders.aspx";                            Shot "13-don-cua-toi"
    Go "/OrderDetail.aspx?id=61";                 Shot "14-chi-tiet-don-da-danh-gia" $true
    Go "/Invoice.aspx?id=61";                     Shot "15-hoa-don" $true
    Go "/Account.aspx";                           Shot "16-tai-khoan"
    Go "/" 2500
    Js "document.getElementById('mascotBtn').click(); document.getElementById('tabStaff').click(); 1" | Out-Null
    Start-Sleep -Milliseconds 2000;               Shot "17-chat-nhan-vien"
    Logout

    Write-Host "== Quan tri =="
    Login "admin"
    Go "/admin/Default.aspx";                     Shot "20-qt-tong-quan"
    Go "/admin/Dashboard.aspx?from=2026-10-15&to=2026-12-14" 3500; Shot "21-qt-thong-ke" $true
    Go "/admin/Orders.aspx";                      Shot "22-qt-don-hang"
    Go "/admin/OrderDetail.aspx?id=62";           Shot "23-qt-xu-ly-don" $true
    Go "/admin/Books.aspx";                       Shot "24-qt-sach"
    Go "/admin/BookEdit.aspx?id=35";              Shot "25-qt-sua-sach" $true
    Go "/admin/Categories.aspx?parent=2";         Shot "26-qt-danh-muc"
    Go "/admin/Accounts.aspx";                    Shot "27-qt-tai-khoan"
    Go "/admin/Chat.aspx?u=khach" 3000;           Shot "28-qt-chat"
    Logout

    Write-Host "== Dien thoai =="
    Size 390 844 $true
    Go "/" 3000;                                  Shot "30-dien-thoai-trang-chu"
    Go "/ViewBook.aspx?id=35";                    Shot "31-dien-thoai-chi-tiet"
    Size 1366 900

    Write-Host "== Email (file .eml) =="
    $mail = Get-ChildItem (Join-Path $root "BookStoreWeb\App_Data\Mail") -Filter *.eml -ErrorAction SilentlyContinue | Sort-Object LastWriteTime | Select-Object -Last 1
    if ($mail) {
        $py = "import email,sys; from email import policy; m=email.message_from_bytes(open(sys.argv[1],'rb').read(),policy=policy.default); open(sys.argv[2],'w',encoding='utf-8').write(m.get_body(('html',)).get_content())"
        $htmlFile = Join-Path $env:TEMP "email-xem.html"
        python -c $py $mail.FullName $htmlFile
        Send-Cdp "Page.navigate" ('{"url":"file:///' + ($htmlFile -replace '\\', '/') + '"}') | Out-Null
        Start-Sleep -Milliseconds 1500
        Shot "18-email-don-hang" $true
    }
}
finally {
    if ($client) { $client.Dispose() }
    if ($proc -and -not $proc.HasExited) { Stop-Process -Id $proc.Id -Force }
    Start-Sleep -Milliseconds 500
    Remove-Item -Recurse -Force $profileDir -ErrorAction SilentlyContinue
}
Write-Host ("Xong. Anh nam o " + $out)
