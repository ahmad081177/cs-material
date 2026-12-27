# Check that every snippet in tools/verify/must-fail/*.cs FAILS to compile (each one is a line a slide or
# homework sheet calls «خطأ برمجيّ» / "the code is not valid").
#   powershell -ExecutionPolicy Bypass -File tools\verify\run-must-fail.ps1
# PASS = the compiler rejected it (as the slide claims). FAIL = it compiled, so the slide's claim is wrong.
# The first line of each snippet is a comment "// CLAIM: <lesson/slide> — <why it should fail>".
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$files = Get-ChildItem (Join-Path $PSScriptRoot "must-fail") -Filter *.cs | Sort-Object Name
$pass = 0; $fail = 0; $wrong = @()
foreach ($f in $files) {
    $dir = Join-Path $root ".scratch\mustfail\$($f.BaseName)"
    New-Item -ItemType Directory -Force $dir | Out-Null
@'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Unit4.cs" />
    <Compile Include="Snippet.cs" />
  </ItemGroup>
</Project>
'@ | Set-Content "$dir\mf.csproj" -Encoding utf8
    Copy-Item (Join-Path $PSScriptRoot "Unit4.cs") "$dir\Unit4.cs" -Force
    Copy-Item $f.FullName "$dir\Snippet.cs" -Force
    (Get-Item "$dir\Snippet.cs").LastWriteTime = Get-Date
    $claim = (Get-Content $f.FullName -TotalCount 1)
    $out = dotnet build "$dir\mf.csproj" --nologo -v q 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        $err = ([regex]::Match($out, 'error CS\d+: [^\r\n\[]+')).Value
        Write-Host "PASS $($f.Name)  ($err)" -ForegroundColor Green; $pass++
    } else {
        Write-Host "FAIL $($f.Name)  compiled, but the lesson says it is an error.  $claim" -ForegroundColor Red; $fail++; $wrong += $f.Name
    }
}
Write-Host "--------------------------------------------"
Write-Host "PASS: $pass   FAIL: $fail" -ForegroundColor ($(if ($fail -eq 0) { 'Green' } else { 'Red' }))
if ($wrong.Count) { Write-Host "Claims to fix: $($wrong -join ', ')" -ForegroundColor Red }
