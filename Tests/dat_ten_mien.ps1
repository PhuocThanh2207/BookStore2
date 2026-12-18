# Cho web chay o http://nhasachdongthap:8086 (chi tren may nay). Chay bang quyen Administrator.
$ten  = "nhasachdongthap"
$hosts = "$env:SystemRoot\System32\drivers\etc\hosts"

# 1. Tro ten mien ve chinh may (127.0.0.1)
if (-not (Select-String -Path $hosts -Pattern "\s$ten(\s|$)" -Quiet)) {
    Add-Content -Path $hosts -Value "`r`n127.0.0.1`t$ten" -Encoding ASCII
    Write-Host "Da them $ten vao file hosts"
} else { Write-Host "File hosts da co $ten" }

# 2. Cho IIS Express (chay khong can Admin) nghe ten mien nay tren cong 8086
#    Site co them ten khac ngoai localhost thi IIS Express cung can quyen cho localhost
#    (sddl WD = Everyone, khong phu thuoc ngon ngu Windows)
foreach ($h in @($ten, "localhost")) {
    netsh http delete urlacl url=http://${h}:8086/ | Out-Null
    netsh http add urlacl url=http://${h}:8086/ sddl="D:(A;;GX;;;WD)"
}

ipconfig /flushdns | Out-Null
Write-Host "Xong. Mo: http://${ten}:8086/"
