# ownership-guard.ps1 - runs BEFORE every build. Fails (exit 1) if a mod does another owner's job (OWNERSHIP.md).
#   Names     -> Nemesis only.  Other mods may not build names from their own lists.
#   Law       -> Downed only.   Other mods may not call wanted / bounty natives.
#   Captives  -> Hostage owns the lifecycle. Outfit may not drop a captive from its books without reporting it.
# An exception is allowed only if (a) the line or one of the 15 lines above carries "OWNER-FALLBACK <rule>", or
# (b) it is listed in tools\ownership-allow.txt (mod|file|rule|text|reason) - every entry needs a reason.
# Usage: powershell -File tools\ownership-guard.ps1 [-Mods Outfit-live,Hostage-live]   (default: all)
param([string[]]$Mods, [string]$Root = 'C:\Users\mikef\modder\src\decomp')
$ErrorActionPreference = 'Stop'
$root = $Root
$allowFile = 'C:\Users\mikef\modder\tools\ownership-allow.txt'
$owner = @{ names = 'Nemesis-live'; law = 'Downed-live'; captives = 'Hostage-live' }

$allow = @()
if (Test-Path $allowFile) {
  foreach ($l in Get-Content $allowFile) {
    if ($l -match '^\s*#' -or $l.Trim() -eq '') { continue }
    $p = $l.Split('|')
    if ($p.Count -lt 5 -or $p[4].Trim() -eq '') { Write-Output "GUARD ERROR: allow line without a reason: $l"; exit 2 }
    $allow += [pscustomobject]@{ Mod = $p[0].Trim(); File = $p[1].Trim(); Rule = $p[2].Trim(); Text = $p[3].Trim(); Why = $p[4].Trim() }
  }
}

$rules = @(
  @{ Rule = 'names'; Rx = '(?i)string\[\]\s+_?\w*(first|last|surname|given|forename)\w*\s*=' ; What = 'own first/last name list' },
  @{ Rule = 'names'; Rx = '\w+\[[^\]\r\n]{1,80}\]\s*\+\s*" "\s*\+\s*\w+\[' ; What = 'builds "First Last" from its own lists' },
  @{ Rule = 'law';   Rx = '(?i)\b(CLEAR_WANTED_SCORE|CLEAR_PLAYER_WANTED_LEVEL|SET_PLAYER_WANTED_LEVEL|SET_BOUNTY|CLEAR_BOUNTY|CLEAR_PLAYER_PAST_CRIMES|_SET_BOUNTY_HUNTER_PURSUIT_CLEARED)\b' ; What = 'wanted/bounty native' },
  @{ Rule = 'law';   Rx = '(?i)\b(444530670779643165|5641771649805875878|665016653387336985|14370745770113830298|0x062B4A4A3396351D|0x4E4B996C928C7AA6|0x093A9D1F72DF0D19|0xC76F252371150D9A)' ; What = 'wanted/bounty native hash' },
  @{ Rule = 'law';   Rx = '\bN\.(ClearWantedLevel|ClearWantedScore|ClearBounty|SetBounty)\(' ; What = 'wanted/bounty wrapper' },
  @{ Rule = 'captives'; Rx = '\b(CaptiveSave\.Remove(All)?|Escorts\.Remove(All)?|CrewEscorts\.RemoveAll)\(' ; What = 'drops a captive from the books' }
)

$dirs = Get-ChildItem $root -Directory | Where-Object { -not $Mods -or $Mods -contains $_.Name }
$fails = @(); $allowed = @(); $checked = 0
foreach ($d in $dirs) {
  foreach ($f in Get-ChildItem $d.FullName -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' }) {
    $lines = [IO.File]::ReadAllLines($f.FullName); $checked++
    $rel = $f.FullName.Substring($d.FullName.Length + 1)
    for ($i = 0; $i -lt $lines.Length; $i++) {
      $line = $lines[$i]
      foreach ($r in $rules) {
        if ($owner[$r.Rule] -eq $d.Name) { continue }
        if ($line -notmatch $r.Rx) { continue }
        $t = $line.TrimStart()
        if ($t.StartsWith('//')) { continue }
        # const declarations in a mod's own native table are not calls
        if ($r.Rule -eq 'law' -and $t -match '^(public|internal|private)\s+const\s+ulong\s') {
          # still flagged unless the mod is the owner: a non-owner has no reason to keep the hash
        }
        $ok = $false; $why = ''
        $from = [Math]::Max(0, $i - 15)
        for ($k = $from; $k -le $i; $k++) { if ($lines[$k] -match ('OWNER-FALLBACK\s+' + $r.Rule)) { $ok = $true; $why = 'OWNER-FALLBACK marker'; break } }
        if (-not $ok -and $r.Rule -eq 'captives') {
          for ($k = [Math]::Max(0, $i - 3); $k -lt $i; $k++) { if ($lines[$k] -match 'CapGone07537\(|Captive07537\(') { $ok = $true; $why = 'reported to Hostage'; break } }
        }
        if (-not $ok) {
          foreach ($a in $allow) {
            if ($a.Mod -eq $d.Name -and $a.Rule -eq $r.Rule -and $rel -like $a.File -and $line.Contains($a.Text)) { $ok = $true; $why = 'allow: ' + $a.Why; break }
          }
        }
        $hit = "$($d.Name)\$rel`:$($i+1) [$($r.Rule)] $($r.What): $($t.Substring(0,[Math]::Min(140,$t.Length)))"
        if ($ok) { $allowed += "$hit  <- $why" } else { $fails += $hit }
      }
    }
  }
}
Write-Output "OWNERSHIP GUARD: $checked files in $($dirs.Count) mods, $($allowed.Count) allowed exceptions, $($fails.Count) violations"
if ($env:GUARD_VERBOSE) { $allowed | ForEach-Object { "  allowed  $_" } }
if ($fails.Count -gt 0) { $fails | ForEach-Object { "  VIOLATION $_" }; Write-Output 'GUARD FAILED - build stopped. Route the job to its owner (OWNERSHIP.md).'; exit 1 }
Write-Output 'GUARD PASSED'
exit 0
