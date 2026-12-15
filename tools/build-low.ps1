param([string]$proj, [switch]$GameRunningOk)
# 14 Dec 2026 02:07 Athens: Mike "START BUILDING REGARDLESS THAT IM PLAYING. BUILD NOW." -GameRunningOk skips only the
# RDR2 check for that call; the build still runs at Idle priority, one node, no compiler server. Never installs.
# 13 Dec 2026: OWNERSHIP.md guard runs first - a build that breaks one-owner-per-job never compiles.
$g = & powershell -NoProfile -File 'C:\Users\mikef\modder\tools\ownership-guard.ps1'
$g | Select-Object -First 30
if ($LASTEXITCODE -ne 0) { 'Build FAILED: ownership guard'; return }
if ((Get-Process RDR2 -ErrorAction SilentlyContinue) -and -not $GameRunningOk) { 'Build FAILED: RDR2 is running (16 GB RAM rule)'; return }
$dn="C:\Users\mikef\modder\dot-records-20261203-013645\sdk-dotnet8\dotnet.exe"
$log=[IO.Path]::GetTempFileName()
$p=Start-Process -FilePath $dn -ArgumentList @('build',"`"$proj`"",'-c','Release','-nologo','-v','q','--no-restore','-m:1','-nodeReuse:false','-p:UseSharedCompilation=false') -NoNewWindow -PassThru -RedirectStandardOutput $log
try { $p.PriorityClass='Idle' } catch {}
$p.WaitForExit()
$out=Get-Content $log; Remove-Item $log -ErrorAction SilentlyContinue
$out | Select-String ' error ' | Select -First 8 | % { $_.Line.Substring(0,[Math]::Min(250,$_.Line.Length)) }
$out | Select-String 'Error\(s\)|Build succeeded' | % Line
# no compiler server / MSBuild node left behind holding RAM while RDR2 runs
Get-CimInstance Win32_Process -Filter "Name='dotnet.exe'" | ? { $_.CommandLine -match 'VBCSCompiler|MSBuild.dll' -and $_.CommandLine -match 'sdk-dotnet8' } | % { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
