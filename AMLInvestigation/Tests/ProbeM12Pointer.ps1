param(
  [ValidateRange(1,5)][int]$Count=2,
  [ValidateSet(1366,1920)][int]$Width=1366,
  [ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Batch=('probe-'+[guid]::NewGuid().ToString('N')),
  [switch]$MotionOn,[switch]$Trace,[switch]$Reference
)
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$exe=Join-Path $project 'Builds/M12/Windows/Northline-M12.exe'
$assembly=Join-Path $project 'Builds/M12/Windows/Northline-M12_Data/Managed/Assembly-CSharp.dll'
$outRoot=Join-Path $project "Docs/TestEvidence/M12-pointer-investigation/$Batch"
if(Test-Path -LiteralPath $outRoot){throw "Probe batch already exists; choose a new Batch to preserve evidence: $outRoot"}
New-Item -ItemType Directory $outRoot | Out-Null
$before=@{exe=(Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash;assembly=(Get-FileHash -LiteralPath $assembly -Algorithm SHA256).Hash}
$before | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $outRoot 'build-hashes.json')
$height=if($Width -eq 1366){768}else{1080}
for($run=1;$run -le $Count;$run++){
  $out=Join-Path $outRoot "run-$run"
  $fixture=Join-Path $project ('Temp/M12-tests/pointer-'+[guid]::NewGuid().ToString('N'))
  New-Item -ItemType Directory -Force $out | Out-Null
  $log=Join-Path $out 'player.log'
  $playerArgs=@('--m9-diagnostics',('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),'-screen-width',$Width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
  if($MotionOn){$playerArgs+='--m12-motion-on'}
  if($Trace){$playerArgs+='--m12-pointer-trace'}
  if($Reference){$playerArgs+='--m12-pointer-reference'}
  $started=[DateTime]::UtcNow
  $player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -ArgumentList $playerArgs
  $deadline=[DateTime]::UtcNow.AddSeconds(20)
  while(!$player.HasExited -and $player.MainWindowHandle -eq 0 -and [DateTime]::UtcNow -lt $deadline){Start-Sleep -Milliseconds 100;$player.Refresh()}
  $activation=New-Object -ComObject WScript.Shell
  try{$activation.AppActivate($player.Id) | Out-Null}finally{[Runtime.InteropServices.Marshal]::ReleaseComObject($activation) | Out-Null}
  if(!$player.WaitForExit(180000)){Stop-Process -Id $player.Id -Force;throw "Owned test player timed out: $out"}
  $resultFile=Join-Path $out 'result.txt'
  $result=Get-Content -LiteralPath $resultFile -Raw
  Write-Output "$Batch run=$run width=$Width animated=$MotionOn $result"
  if((Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash -ne $before.exe -or (Get-FileHash -LiteralPath $assembly -Algorithm SHA256).Hash -ne $before.assembly){throw 'Build changed during bounded probe'}
  if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $resultFile).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){throw "Probe failed; evidence retained: $out"}
  if(!$result.Trim().EndsWith("${Width}x${height}")){throw 'Probe rendered at unexpected dimensions'}
}
