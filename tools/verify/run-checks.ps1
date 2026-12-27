# Run ALL self-check programs and print one summary.
#   powershell -ExecutionPolicy Bypass -File tools\verify\run-checks.ps1            (all folders)
#   powershell -ExecutionPolicy Bypass -File tools\verify\run-checks.ps1 mock       (one folder)
# Folders under tools/verify/: oop (OOP lessons + sheets), content (new lessons/sheets), mock (mock exams).
# Each program prints "PASS <label>" / "FAIL <label>" lines. A program that does not compile shows the compiler errors.
param([string]$Only = "")
$folders = @("oop", "content", "mock") | Where-Object { $Only -eq "" -or $_ -eq $Only }
$pass = 0; $fail = 0; $broken = @()
foreach ($d in $folders) {
    $dir = Join-Path $PSScriptRoot $d
    if (-not (Test-Path $dir)) { continue }
    foreach ($f in (Get-ChildItem $dir -Filter *.cs | Sort-Object Name)) {
        Write-Host "=== $d/$($f.Name) ===" -ForegroundColor Cyan
        $out = & (Join-Path $PSScriptRoot "run.ps1") $f.FullName 2>&1 | Out-String
        Write-Host $out
        $p = ([regex]::Matches($out, '(?m)^PASS ')).Count
        $x = ([regex]::Matches($out, '(?m)^FAIL ')).Count
        if ($p + $x -eq 0) { $broken += "$d/$($f.Name)" }
        $pass += $p; $fail += $x
    }
}
Write-Host "--------------------------------------------"
Write-Host "PASS: $pass   FAIL: $fail" -ForegroundColor ($(if ($fail -eq 0) { 'Green' } else { 'Red' }))
if ($broken.Count) { Write-Host "Did not compile / no checks ran: $($broken -join ', ')" -ForegroundColor Red }
