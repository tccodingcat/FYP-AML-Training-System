param([ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Phase)
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$out=Join-Path $project "Docs/TestEvidence/R1-restore/$Phase"
if(Test-Path -LiteralPath $out){throw 'Choose a fresh phase name to preserve evidence'}
New-Item -ItemType Directory -Force $out | Out-Null
$fixture=Join-Path $project ('Temp/M12-tests/r1-'+[guid]::NewGuid().ToString('N'))
$exe=Join-Path $project 'Builds/M12/Windows/Northline-M12.exe'
$log=Join-Path $out 'player.log'
$started=[DateTime]::UtcNow
$player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -ArgumentList @('--m9-diagnostics',('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),'--r1-restore-checks','-screen-width','1366','-screen-height','768','-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
if(!$player.WaitForExit(120000)){Stop-Process -Id $player.Id -Force;throw 'Owned R1 verification player timed out'}
$resultFile=Join-Path $out 'result.txt';$result=Get-Content -LiteralPath $resultFile -Raw
Write-Output "$Phase $result"
if($player.ExitCode -ne 0 -or (Get-Item $resultFile).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS') -or !$result.Trim().EndsWith('1366x768')){throw "R1 restore contract verification failed: $log"}
