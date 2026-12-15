# ownership-postbuild.ps1 - runs AFTER the builds, before anything is offered to Mike.
#  1) Guard again on the final source.
#  2) Bus contracts: every owner bus is published once, by its owner, and every caller casts it to the SAME delegate type
#     (a wrong cast = silent null = the old "two mods doing one job" bug).
#  3) Built DLLs: right FileVersion, and the owner bus names are really compiled in.
# Exit 1 on any failure.
param([hashtable]$Expect = @{})
$ErrorActionPreference = 'Stop'
$root = 'C:\Users\mikef\modder\src\decomp'
$fail = 0
function Say($s) { Write-Output $s }

Say '== 1. ownership guard'
& powershell -NoProfile -File 'C:\Users\mikef\modder\tools\ownership-guard.ps1' | ForEach-Object { "   $_" }
if ($LASTEXITCODE -ne 0) { $fail++ }

Say '== 2. owner bus contracts'
$keys = [ordered]@{
  'NemesisMod.v1.NameOf'       = 'Nemesis-live'
  'NemesisMod.v1.Register'     = 'Nemesis-live'
  'NemesisMod.v1.NewName'      = 'Nemesis-live'
  'DownedMod.v1.ClearLaw'      = 'Downed-live'
  'HostageMod.v1.CaptiveState' = 'Hostage-live'
  'HostageMod.v1.CaptiveList'  = 'Hostage-live'
  'OutfitMod.v1.CrewAlive'     = 'Outfit-live'
  'OutfitMod.v1.HostileNear'   = 'Outfit-live'
  'OutfitMod.v1.TurfShareHere' = 'Outfit-live'
}
$files = Get-ChildItem $root -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' }
$text = @{}; foreach ($f in $files) { $text[$f.FullName] = [IO.File]::ReadAllText($f.FullName) }
function Norm($t) { ($t -replace '\s', '') }
foreach ($k in $keys.Keys) {
  $pubs = @(); $uses = @()
  foreach ($kv in $text.GetEnumerator()) {
    $mod = $kv.Key.Substring($root.Length + 1).Split('\')[0]
    $q = [regex]::Escape('"' + $k + '"')
    foreach ($m in [regex]::Matches($kv.Value, 'SetData\(' + $q + '\s*,\s*(?:want\s*\?\s*)?(?:new\s+|\()(Func<[^()]*?>|Action<[^()]*?>|Func<int>|Action)')) { $pubs += [pscustomobject]@{ Mod = $mod; T = (Norm $m.Groups[1].Value) } }
    foreach ($m in [regex]::Matches($kv.Value, 'GetData\(' + $q + '\)\s*(?:as|is)\s+(Func<[^()]*?>|Action<[^()]*?>|Func<int>)')) { $uses += [pscustomobject]@{ Mod = $mod; T = (Norm $m.Groups[1].Value) } }
  }
  $pubMods = @($pubs | Select-Object -ExpandProperty Mod -Unique)
  $types = @($pubs | Select-Object -ExpandProperty T -Unique)
  $line = "   $k : published by " + ($(if ($pubMods) { $pubMods -join ',' } else { 'NOBODY' })) + " as " + ($types -join ' / ') + "; callers " + ($uses.Count)
  $bad = @()
  if ($pubMods.Count -ne 1 -or $pubMods[0] -ne $keys[$k]) { $bad += "owner should be $($keys[$k])" }
  if ($types.Count -gt 1) { $bad += 'published with two types' }
  foreach ($u in $uses) { if ($types.Count -ge 1 -and $u.T -ne $types[0]) { $bad += "$($u.Mod) casts to $($u.T)" } }
  if ($bad.Count) { $fail++; Say ($line + '  FAIL: ' + ($bad -join '; ')) } else { Say ($line + '  OK') }
}

Say '== 3. built DLLs'
$dlls = @(
  @{ P = "$root\Nemesis-live\bin\Release\net48\NemesisMod.dll"; Has = @('NemesisMod.v1.Register', 'NemesisMod.v1.NewName', '[NAMEMISMATCH]') },
  @{ P = "$root\Downed-live\bin\Release\net48\Downed.dll"; Has = @('DownedMod.v1.ClearLaw', '[CREWPICKUP]', '[PARDON]', 'OutfitMod.v1.HostileNear') },
  @{ P = "$root\Hostage-live\bin\Release\net48\Hostage.dll"; Has = @('HostageMod.v1.CaptiveState', '[CAPTIVELOST]', 'DownedMod.v1.ClearLaw') },
  @{ P = "$root\Outfit-live\bin\Release\net48\Outfit.dll"; Has = @('DownedMod.v1.ClearLaw', 'NemesisMod.v1.Register', 'NemesisMod.v1.NewName', 'HostageMod.v1.CaptiveState', '[RESTORE]', 'OutfitMod.v1.CrewAlive') },
  @{ P = "$root\Wounds-live\bin\Release\net48\Wounds.dll"; Has = @('NemesisFirst') },
  @{ P = "$root\TestBench-live\bin\Release\net48\TestBench.dll"; Has = @('[OWNERS] ALL PASS', 'owncaptives') }
)
foreach ($d in $dlls) {
  if (-not (Test-Path $d.P)) { $fail++; Say "   MISSING $($d.P)"; continue }
  $bytes = [IO.File]::ReadAllBytes($d.P); $u16 = [Text.Encoding]::Unicode.GetString($bytes) + "|" + [Text.Encoding]::Unicode.GetString($bytes, 1, $bytes.Length - 1); $u8 = [Text.Encoding]::UTF8.GetString($bytes)
  $miss = @($d.Has | Where-Object { -not ($u16.Contains($_) -or $u8.Contains($_)) })
  $name = Split-Path $d.P -Leaf; $fv = (Get-Item $d.P).VersionInfo.FileVersion
  $want = $Expect[$name]; $verOk = (-not $want) -or ($fv -eq $want) -or ($fv -eq "$want.0")
  if ($miss.Count -or -not $verOk) { $fail++; Say "   $name $fv FAIL: missing $($miss -join ', ') $(if(-not $verOk){"version want $want"})" } else { Say "   $name $fv OK ($($d.Has.Count) owner strings compiled in)" }
}
if ($fail) { Say "POSTBUILD FAILED ($fail)"; exit 1 }
Say 'POSTBUILD PASSED'
exit 0
