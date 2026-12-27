# Compile & run every OOP self-check file (tools/verify/oop/*.cs) and print a summary.
#   pwsh tools/verify/run-oop.ps1            (or: powershell -ExecutionPolicy Bypass -File tools\verify\run-oop.ps1)
# Each file prints lines "PASS <label>" / "FAIL <label>" (with expected vs actual) for every slide/sheet output it checks.
# A file that does not compile shows the compiler errors instead: that is a bug in a lesson example (or in the test file).
$files = Get-ChildItem (Join-Path $PSScriptRoot "oop") -Filter *.cs | Sort-Object Name
$pass = 0; $fail = 0; $broken = @()
foreach ($f in $files) {
    Write-Host "=== $($f.Name) ===" -ForegroundColor Cyan
    $out = & (Join-Path $PSScriptRoot "run.ps1") $f.FullName 2>&1 | Out-String
    Write-Host $out
    $p = ([regex]::Matches($out, '(?m)^PASS ')).Count
    $x = ([regex]::Matches($out, '(?m)^FAIL ')).Count
    if ($p + $x -eq 0) { $broken += $f.Name }
    $pass += $p; $fail += $x
}
Write-Host "--------------------------------------------"
Write-Host "PASS: $pass   FAIL: $fail" -ForegroundColor ($(if ($fail -eq 0) { 'Green' } else { 'Red' }))
if ($broken.Count) { Write-Host "Did not compile / no checks ran: $($broken -join ', ')" -ForegroundColor Red }
