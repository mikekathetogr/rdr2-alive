# Refresh the GitHub repo mikekathetogr/rdr2-alive (private) from the working folders and push.
# Copies source (.cs/.csproj, no bin/obj), the current docs and tools into C:\Users\mikef\modder\review-pack, commits, pushes.
param([string]$Msg = "Update $(Get-Date -Format 'yyyy-MM-dd HH:mm')")
$ErrorActionPreference = 'Continue'; git config --global core.safecrlf false 2>$null
$m = 'C:\Users\mikef\modder'; $repo = "$m\review-pack"; $src = "$m\src\decomp"
Get-ChildItem $src -Recurse -File -Include *.cs,*.csproj | Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' } | ForEach-Object {
  $t = Join-Path "$repo\src" $_.FullName.Substring($src.Length + 1); New-Item -ItemType Directory -Force (Split-Path $t) | Out-Null; Copy-Item $_.FullName $t -Force }
$docs = @('OWNERSHIP.md','BUGS.md','IDEAS.md') + (Get-ChildItem $m -File -Filter 'ROADMAP-*.md' | Sort-Object LastWriteTime | Select-Object -Last 1).Name + (Get-ChildItem $m -File -Filter 'STABILITY-PLAN-*.md' | Sort-Object LastWriteTime | Select-Object -Last 1).Name + (Get-ChildItem $m -File -Filter 'PATCH-NOTES-*.md' | Sort-Object LastWriteTime | Select-Object -Last 1).Name + (Get-ChildItem $m -File -Filter 'after-action-*.md' | Sort-Object LastWriteTime | Select-Object -Last 1).Name
foreach ($d in $docs) { if ($d) { Copy-Item "$m\$d" "$repo\docs\$d" -Force } }
Copy-Item "$m\tools\*.ps1" "$repo\tools\" -Force
Set-Location $repo
git add -A
if (-not (git status --porcelain)) { 'nothing new'; exit 0 }
git -c user.name=mikekathetogr -c user.email=280781719+mikekathetogr@users.noreply.github.com commit -q -m "$Msg`n`nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>"
git push -q origin main
"pushed: $(git log --oneline -1)"
