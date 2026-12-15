param([string]$Dll, [string]$SrcBin, [string]$OldName, [string]$NewName, [string]$PrevVer, [string]$NewVer, [string]$Note, [string]$Repo)
# Stages a new single-DLL build from the previous stage of the same mod. Edits only that DLL's line of install.ps1.
# Want may be written as 'x.y.z' or 'x.y.z.0' - both forms handled.
$ErrorActionPreference = 'Stop'
$u = New-Object Text.UTF8Encoding($true)
$R = "C:\Users\mikef\modder\rdr2"; $old = "$R\$OldName"; $st = "$R\$NewName"
New-Item -ItemType Directory -Force $st | Out-Null
$base = [IO.Path]::GetFileNameWithoutExtension($Dll)
Copy-Item "$SrcBin\$Dll" $st -Force
if (Test-Path "$SrcBin\$base.pdb") { Copy-Item "$SrcBin\$base.pdb" $st -Force }
Get-ChildItem $old -File | Where-Object { $_.Name -notin @($Dll, "$base.pdb", 'install.ps1', 'rollback.ps1', 'README.txt', 'SHA256SUMS.txt') } | ForEach-Object { Copy-Item $_.FullName $st -Force }
$fv = (Get-Item "$st\$Dll").VersionInfo.FileVersion
if ($fv -ne $NewVer -and $fv -ne "$NewVer.0") { throw "built FileVersion $fv, expected $NewVer" }
$s = (Get-FileHash "$st\$Dll").Hash; $prev = (Get-FileHash "$old\$Dll").Hash
$L = [IO.File]::ReadAllLines("$old\install.ps1"); $hit = 0
for ($k = 0; $k -lt $L.Length; $k++) {
  if ($L[$k] -match ("Dll = '" + [regex]::Escape($Dll) + "'")) {
    $hit++
    $L[$k] = $L[$k].Replace("Want = '$PrevVer.0'", "Want = '$NewVer.0'").Replace("Want = '$PrevVer'", "Want = '$NewVer'").Replace("Sha = '$prev'", "Sha = '$s'").Replace("Bases = @{ ", "Bases = @{ '$prev' = 'staged $base $PrevVer'; ")
  }
}
if ($hit -ne 1) { throw "install.ps1 lines for $Dll = $hit" }
$i = ($L -join "`r`n") + "`r`n"; $i = $i.Replace($OldName, $NewName)
if (-not $i.Contains($s)) { throw 'sha not set' }
if (-not ($i.Contains("Want = '$NewVer'") -or $i.Contains("Want = '$NewVer.0'"))) { throw 'version not set' }
[IO.File]::WriteAllText("$st\install.ps1", $i, $u)
[IO.File]::WriteAllText("$st\rollback.ps1", [IO.File]::ReadAllText("$old\rollback.ps1").Replace($OldName, $NewName), $u)
$e = $null; [void][Management.Automation.Language.Parser]::ParseFile("$st\install.ps1", [ref]$null, [ref]$e)
if ($e.Count -gt 0) { throw "install.ps1 parse errors: $($e.Count)" }
("$base $NewVer - $NewName (STAGED). Built $(Get-Date -Format 'yyyy-MM-dd HH:mm') Athens. Cumulative: includes every earlier staged $base build (install this one only).`r`n$Dll SHA-256 $s`r`n`r`n$Note`r`nClean build only; UNPROVEN in game.`r`n`r`n" + [IO.File]::ReadAllText("$old\README.txt")) | Set-Content "$st\README.txt" -Encoding utf8
Get-ChildItem $st -File | Where-Object Name -ne 'SHA256SUMS.txt' | ForEach-Object { "$((Get-FileHash $_.FullName).Hash)  $($_.Name)" } | Set-Content "$st\SHA256SUMS.txt"
$ErrorActionPreference = 'Continue'
if ($Repo) { git -C $Repo add -A 2>$null; git -C $Repo -c user.name=modder -c user.email=modder@local commit -qm "$NewVer $NewName" 2>$null }
"STAGED $NewName $base $NewVer SHA $s"
