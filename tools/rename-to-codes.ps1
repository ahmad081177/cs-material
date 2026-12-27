# Rename lesson files so each file name matches its lesson code (after the 27-Dec-2026 renumbering),
# and update every reference to the old names (manifest, README, reviews, skill notes, lessons, homework).
#   cd D:\ws\personal\school\cs-material
#   powershell -ExecutionPolicy Bypass -File tools\rename-to-codes.ps1
# Then:  git status  →  git commit -am "Rename lesson files to match codes"  →  git push
# Old URLs (e.g. lessons/basics/b14-arrays-1d.html) will stop working after the push.
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$map = [ordered]@{
  "lessons/basics/b24-monte-carlo-pi.html"         = "lessons/basics/b14-monte-carlo-pi.html"
  "lessons/basics/b14-arrays-1d.html"              = "lessons/basics/b15-arrays-1d.html"
  "lessons/basics/b17-nested-loops.html"           = "lessons/basics/b16-nested-loops.html"
  "lessons/basics/b15-array-algorithms.html"       = "lessons/basics/b17-array-algorithms.html"
  "lessons/basics/b16-index-arrays.html"           = "lessons/basics/b18-index-arrays.html"
  "lessons/basics/b18-sorting-searching.html"      = "lessons/basics/b19-sorting-searching.html"
  "lessons/basics/b18x-bank-methods-arrays.html"   = "lessons/basics/b19x-bank-methods-arrays.html"
  "lessons/basics/b21-classes-1.html"              = "lessons/basics/b20-classes-1.html"
  "lessons/basics/b22-classes-2-constructors.html" = "lessons/basics/b21-classes-2-constructors.html"
  "lessons/basics/b23-complex-classes.html"        = "lessons/basics/b22-complex-classes.html"
  "lessons/basics/b19-switch.html"                 = "lessons/basics/b23-switch.html"
  "lessons/basics/b20-arrays-2d.html"              = "lessons/basics/b24-arrays-2d.html"
  "lessons/basics/b20x-bank-switch-2d-nested.html" = "lessons/basics/b24x-bank-switch-2d-nested.html"
  "lessons/ds/d03b-fibonacci-ackermann.html"       = "lessons/ds/d05-fibonacci-ackermann.html"
  "lessons/ds/d04x-bank-recursion-bigo.html"       = "lessons/ds/d05x-bank-recursion-bigo.html"
  "lessons/ds/d05-stack.html"                      = "lessons/ds/d06-stack.html"
  "lessons/ds/d06-queue.html"                      = "lessons/ds/d07-queue.html"
  "lessons/ds/d07-stack-queue.html"                = "lessons/ds/d08-stack-queue.html"
  "lessons/ds/d08-stack-queue-arrays.html"         = "lessons/ds/d09-stack-queue-arrays.html"
  "lessons/ds/d08x-bank-stack-queue.html"          = "lessons/ds/d09x-bank-stack-queue.html"
  "lessons/ds/d09-node.html"                       = "lessons/ds/d10-node.html"
  "lessons/ds/d10-linked-list-1.html"              = "lessons/ds/d11-linked-list-1.html"
  "lessons/ds/d11-linked-list-2.html"              = "lessons/ds/d12-linked-list-2.html"
  "lessons/ds/d12-stack-queue-nodes.html"          = "lessons/ds/d13-stack-queue-nodes.html"
  "lessons/ds/d12x-bank-lists.html"                = "lessons/ds/d13x-bank-lists.html"
  "lessons/ds/d13-binary-trees-1.html"             = "lessons/ds/d14-binary-trees-1.html"
  "lessons/ds/d14-binary-trees-2.html"             = "lessons/ds/d15-binary-trees-2.html"
  "lessons/ds/d15-tree-algorithms.html"            = "lessons/ds/d16-tree-algorithms.html"
  "lessons/ds/d15x-bank-trees.html"                = "lessons/ds/d16x-bank-trees.html"
  "lessons/ds/d16-exam-workshop.html"              = "lessons/ds/d17-exam-workshop.html"
}

# 1) git mv in two phases (old -> temp -> new) so no rename can collide with another file.
$i = 0
foreach ($old in $map.Keys) {
  $i++; $src = "site/$old"
  if (-not (Test-Path $src)) { Write-Host "skip (not found): $src" -ForegroundColor Yellow; continue }
  git mv $src "site/$old.tmp$i"
}
$i = 0
foreach ($old in $map.Keys) {
  $i++; $tmp = "site/$old.tmp$i"
  if (Test-Path $tmp) { git mv $tmp ("site/" + $map[$old]) }
}

# 2) Replace references (file names only, with a placeholder pass so replacements never chain).
$names = @{}
foreach ($old in $map.Keys) { $names[(Split-Path $old -Leaf)] = (Split-Path $map[$old] -Leaf) }
$targets = @("site/assets/manifest.js", "README.md") +
  (Get-ChildItem reviews -Filter *.md -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName }) +
  (Get-ChildItem .claude/skills/build-lesson -Recurse -Filter *.md -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName }) +
  (Get-ChildItem site -Recurse -Filter *.html | ForEach-Object { $_.FullName })
$changed = 0
foreach ($t in $targets) {
  if (-not (Test-Path $t)) { continue }
  $text = [IO.File]::ReadAllText((Resolve-Path $t), [Text.Encoding]::UTF8)
  $orig = $text; $k = 0
  foreach ($n in $names.Keys) { $k++; $text = $text.Replace($n, "@@REN$k@@") }
  $k = 0
  foreach ($n in $names.Keys) { $k++; $text = $text.Replace("@@REN$k@@", $names[$n]) }
  if ($text -ne $orig) { [IO.File]::WriteAllText((Resolve-Path $t), $text, (New-Object Text.UTF8Encoding($false))); $changed++; Write-Host "updated: $t" }
}
Write-Host "Renamed $($map.Count) files, updated references in $changed files." -ForegroundColor Green
Write-Host "Optional: python tools\build_index.py   (regenerates manifest.js from the lesson files)"
