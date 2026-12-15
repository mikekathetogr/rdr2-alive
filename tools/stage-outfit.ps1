param([string]$OldName, [string]$NewName, [string]$PrevVer, [string]$NewVer, [string]$Note)
# Stages a new Outfit build from the previous Outfit stage (keeps TestBench). Edits only the Outfit line of install.ps1.
$ErrorActionPreference = 'Stop'
$u = New-Object Text.UTF8Encoding($true)
$R = "C:\Users\mikef\modder\rdr2"; $old = "$R\$OldName"; $st = "$R\$NewName"
New-Item -ItemType Directory -Force $st | Out-Null
$ob = (Get-ChildItem C:\Users\mikef\modder\src\decomp\Outfit-live\bin\Release -Recurse -Filter Outfit.dll | Sort-Object LastWriteTime -Descending | Select-Object -First 1).DirectoryName
Copy-Item "$ob\Outfit.dll", "$ob\Outfit.pdb" $st -Force
Copy-Item "$old\TestBench.dll", "$old\TestBench.pdb" $st -Force
$fv = (Get-Item "$st\Outfit.dll").VersionInfo.FileVersion
if ($fv -ne "$NewVer.0") { throw "built FileVersion $fv, expected $NewVer.0" }
$s = (Get-FileHash "$st\Outfit.dll").Hash; $prev = (Get-FileHash "$old\Outfit.dll").Hash
$L = [IO.File]::ReadAllLines("$old\install.ps1")
for ($k = 0; $k -lt $L.Length; $k++) {
  if ($L[$k] -match "Dll = 'Outfit\.dll'") {
    $L[$k] = $L[$k].Replace("Want = '$PrevVer.0'", "Want = '$NewVer.0'").Replace("Sha = '$prev'", "Sha = '$s'").Replace("Bases = @{ ", "Bases = @{ '$prev' = 'staged Outfit $PrevVer'; ")
  }
}
$i = ($L -join "`r`n") + "`r`n"; $i = $i.Replace($OldName, $NewName)
if (-not $i.Contains($s)) { throw 'sha not set' }; if (-not $i.Contains("'$NewVer.0'")) { throw 'version not set' }
[IO.File]::WriteAllText("$st\install.ps1", $i, $u)
[IO.File]::WriteAllText("$st\rollback.ps1", [IO.File]::ReadAllText("$old\rollback.ps1").Replace($OldName, $NewName), $u)
$e = $null; [void][Management.Automation.Language.Parser]::ParseFile("$st\install.ps1", [ref]$null, [ref]$e)
if ($e.Count -gt 0) { throw "install.ps1 parse errors: $($e.Count)" }
("Outfit $NewVer - $NewName (STAGED). Built $(Get-Date -Format 'd MMM yyyy HH:mm') Athens. Cumulative, includes every earlier staged Outfit + TestBench 0.1.95 (install this one only).`r`nOutfit.dll SHA-256 $s`r`n`r`n$Note`r`nClean build only; UNPROVEN in game.`r`n`r`n" + [IO.File]::ReadAllText("$old\README.txt")) | Set-Content "$st\README.txt" -Encoding utf8
Get-ChildItem $st -File | Where-Object Name -ne 'SHA256SUMS.txt' | ForEach-Object { "$((Get-FileHash $_.FullName).Hash)  $($_.Name)" } | Set-Content "$st\SHA256SUMS.txt"
$ErrorActionPreference = 'Continue'; $g = "C:\Users\mikef\modder\src\decomp\Outfit-live"; git -C $g add -A 2>$null; git -C $g -c user.name=modder -c user.email=modder@local commit -qm "$NewVer $NewName" 2>$null
"STAGED $NewName Outfit $NewVer SHA $s"
