# Stability 14 Dec 2026: "did it fire?" report after a play session. Read-only: it only reads the game logs.
# Usage: & C:\Users\mikef\modder\tools\session-report.ps1 [-Since '2026-12-14 20:00']
# Lists, per feature, how many times it fired in this session; features at 0 are flagged so a silent feature
# (like gun loot on 13-14 Dec) is caught by us, not by Mike. Also lists rule-checker fixes ([INVARIANT]),
# log-cap hits ([LOGCAP]) and errors.
param([string]$Since = '')
$S = 'C:\Program Files\Rockstar Games\Red Dead Redemption 2\scripts'
$logs = 'Outfit','Hostage','Wounds','Downed','Favors'
if (-not $Since) {
  $first = Get-Content "$S\Hostage.log" -TotalCount 1 -ErrorAction SilentlyContinue
  if ($first -match '^(\d{4}-\d\d-\d\d \d\d:\d\d)') { $Since = $Matches[1] } else { $Since = (Get-Date).ToString('yyyy-MM-dd') }
}
$lines = @{}
$grudges = Join-Path $env:USERPROFILE 'Documents\Rockstar Games\Red Dead Redemption 2\enRAGE\grudges.log'
foreach ($l in $logs) {
  $f = "$S\$l.log"
  if (Test-Path $f) { $lines[$l] = @(Get-Content $f -ErrorAction SilentlyContinue | Where-Object { $_.Length -ge 16 -and $_.Substring(0,16) -ge $Since }) } else { $lines[$l] = @() }
}
# feature = log, tag (regex), what Mike would have done for it to fire
$features = @(
  @('Outfit','\[LOOTAREA\].*took|pick up \d+ gun','loot an area with guns down'),
  @('Outfit','\[BODYGUNS\]','loot bodies'),
  @('Outfit','\[TIPAGGRO\]','ride up to a tip site'),
  @('Outfit','\[TIPPAY\]','clear a tip site'),
  @('Outfit','\[CROSSRAID\]','ransom double-cross while at camp'),
  @('Outfit','\[CELLAR\]','buy a captive post'),
  @('Outfit','\[BREAK\]','question a captive held 1+ days'),
  @('Outfit','ESCORT arrived','send captives to camp'),
  @('Outfit','\[ESCORTWALK\].*on paper','escort leaves your sight'),
  @('Outfit','law stays out - your camp','fight at your camp'),
  @('Hostage','\[PROTECTTIED\]','tie a man who gave up'),
  @('Hostage','\[RETREAT\] side .* falls back','enemies fall back (lose half their men, or you pull away)'),
  @('Hostage','\[RETREAT\] ped .* goes back for wounded','a retreating man goes back for a wounded mate'),
  @('Hostage','captive bus HostageMod.v1.IsCaptive published','Hostage answers who is a captive (owner)'),
  @('Hostage','\[TEAMGRIT\] .* breaks:','a gang breaks on team grit'),
  @('Hostage','\[TEAMGRIT\] ped .* gives up as his side breaks','a coward gives up when his side breaks'),
  @('Hostage','\[TEAMGRIT\] .* regroups','a broken gang regroups and comes back'),
  @('Hostage','\[TEAMGRIT\] your crew breaks','your crew breaks'),
  @('Outfit','\[CREWBREAK\] .* falls back to you','a crewman falls back to you'),
  @('Hostage','\[DOWNFLOW\]','downed captive reaches for a gun'),
  @('Hostage','\[GRIT\]','hold a man up'),
  @('Hostage','gives up','make a man surrender'),
  @('Wounds','\[NOKNOCKBACK\]','any fight'),
  @('Wounds',' dies: ','any wounded man dies'),
  @('Downed','gangwar:|gang war','gang fight'),
  @('Favors','You earned|reward','finish a favour')
)
$out = New-Object System.Collections.Generic.List[string]
$out.Add("SESSION REPORT since $Since")
$out.Add('')
$out.Add('FEATURES (0 = never fired: either it did not come up, or it is broken)')
foreach ($ft in $features) {
  $n = @($lines[$ft[0]] | Where-Object { $_ -match $ft[1] }).Count
  $flag = if ($n -eq 0) { '  <-- 0' } else { '' }
  $out.Add(('{0,-8} {1,-34} {2,5}   ({3}){4}' -f $ft[0], $ft[1], $n, $ft[2], $flag))
}
$out.Add('')
$out.Add('RULE CHECKER FIXES ([INVARIANT])')
if (Test-Path $grudges) {
  $g = @(Get-Content $grudges -ErrorAction SilentlyContinue | Where-Object { $_ -match '\[INVARIANT\]' })
  if ($g.Count) { $out.Add("Nemesis : $($g.Count) (whole grudges.log)"); $g | ForEach-Object { if ($_ -match '\[INVARIANT\] (\S+)') { $Matches[1] } } | Group-Object | ForEach-Object { $out.Add("   $($_.Count) x $($_.Name)") } }
}
foreach ($l in $logs) {
  $hits = @($lines[$l] | Where-Object { $_ -match '\[INVARIANT\]' })
  if ($hits.Count) {
    $out.Add("$l : $($hits.Count)")
    $hits | ForEach-Object { if ($_ -match '\[INVARIANT\] (\S+)') { $Matches[1] } } | Group-Object | Sort-Object Count -Descending | ForEach-Object { $out.Add("   $($_.Count) x $($_.Name)") }
  }
}
$out.Add('')
$out.Add('LOG HEALTH')
$newest = ($logs | ForEach-Object { if ($lines[$_].Count) { $lines[$_][-1].Substring(0,19) } } | Sort-Object | Select-Object -Last 1)
foreach ($l in $logs) {
  $cap = @($lines[$l] | Where-Object { $_ -match '\[LOGCAP\]|MaxLines|line limit' }).Count
  $err = @($lines[$l] | Where-Object { $_ -match '\[ERROR|\[ERR|Exception' }).Count
  $last = if ($lines[$l].Count) { $lines[$l][-1].Substring(0,19) } else { 'no lines' }
  $silent = ''
  if ($lines[$l].Count -and $newest) { try { if (([datetime]$newest - [datetime]$last).TotalMinutes -gt 15) { $silent = '  WENT SILENT ' + [int]([datetime]$newest - [datetime]$last).TotalMinutes + ' min before the others' } } catch {} }
  $out.Add(('{0,-8} lines {1,6}  last {2}  errors {3,4}{4}{5}' -f $l, $lines[$l].Count, $last, $err, $(if ($cap) { '  LOG HIT ITS CAP' } else { '' }), $silent))
}
$out
