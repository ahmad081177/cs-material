# Compile & run a C# snippet file with the Unit4 helper classes available.
#   pwsh tools/verify/run.ps1 path\to\Snippet.cs
# The snippet must contain its own `static void Main`. `using Unit4.CollectionsLib;` gives Stack/Queue/Node/BinNode.
# A throw-away project is created in .scratch/verify (git-ignored); your snippet is never modified.
param([Parameter(Mandatory)][string]$Snippet)
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
# one build dir per snippet path => safe to run many verifications in parallel (different agents)
$key  = [System.BitConverter]::ToString([System.Security.Cryptography.MD5]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes((Resolve-Path $Snippet).Path))).Replace("-","").Substring(0,10)
$dir  = Join-Path $root ".scratch\verify\$key"
New-Item -ItemType Directory -Force $dir | Out-Null
if (-not (Test-Path "$dir\verify.csproj")) {
@'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Unit4.cs" />
    <Compile Include="Snippet.cs" />
  </ItemGroup>
</Project>
'@ | Set-Content "$dir\verify.csproj" -Encoding utf8
}
Copy-Item (Join-Path $PSScriptRoot "Unit4.cs") "$dir\Unit4.cs" -Force
Copy-Item $Snippet "$dir\Snippet.cs" -Force
# Copy-Item keeps the source mtime; a snippet older than the last build would be skipped as "up to date" and STALE code would run.
(Get-Item "$dir\Snippet.cs").LastWriteTime = Get-Date
(Get-Item "$dir\Unit4.cs").LastWriteTime = Get-Date
dotnet run --project "$dir\verify.csproj" --nologo -v q
