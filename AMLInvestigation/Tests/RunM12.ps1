param([int[]]$Widths=@(1366,1920),[switch]$MotionOn)
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$logs=Join-Path $project 'Temp/M12-tests/player'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
foreach($width in $Widths){
  $height=if($width -eq 1366){768}else{1080}
  $out=Join-Path $project "Docs/TestEvidence/M12-$width"
  if($MotionOn){$out=Join-Path $out 'MotionOn'}
  $fixture=Join-Path $logs ('workflow-'+[guid]::NewGuid().ToString('N'))
  foreach($mode in '--m9-diagnostics','--m9-reload'){
    $started=[DateTime]::UtcNow
    $log=Join-Path $logs "$width-$MotionOn-$($mode.TrimStart('-')).log"
    $playerArgs=@($mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),'-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
    if($MotionOn){$playerArgs+='--m12-motion-on'}
    $player=Start-Process -FilePath (Join-Path $project 'Builds/M12/Windows/Northline-M12.exe') -WindowStyle Normal -PassThru -ArgumentList $playerArgs
    $deadline=[DateTime]::UtcNow.AddSeconds(20)
    while(!$player.HasExited -and $player.MainWindowHandle -eq 0 -and [DateTime]::UtcNow -lt $deadline){Start-Sleep -Milliseconds 100; $player.Refresh()}
    # World input intentionally requires genuine native focus; activate only our new test process once.
    $activation=New-Object -ComObject WScript.Shell
    $activation.AppActivate($player.Id) | Out-Null
    [Runtime.InteropServices.Marshal]::ReleaseComObject($activation) | Out-Null
    $player.WaitForExit()
    $resultFile=Join-Path $out $(if($mode -eq '--m9-reload'){'reload-result.txt'}else{'result.txt'})
    $result=Get-Content -LiteralPath $resultFile -Raw
    Write-Output "M12 $width animated=$MotionOn $mode $result"
    if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $resultFile).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){throw "M12 failed: $log"}
    if(!$result.Trim().EndsWith("${width}x${height}")){throw "Native render size differs from requested ${width}x${height}: $result"}
  }
}
