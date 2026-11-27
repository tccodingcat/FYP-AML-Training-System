param([int[]]$Widths=@(1366,1920),[ValidateSet('M7','M8')][string]$Milestone='M7')
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$exe=Join-Path $project "Builds/$Milestone/Windows/Northline-$Milestone.exe"
$logs=Join-Path $project "Temp/$Milestone-tests"
New-Item -ItemType Directory -Force -Path $logs | Out-Null
foreach($width in $Widths){
    $height=if($width -eq 1366){768}else{1080}
    $out=Join-Path $project "Docs/TestEvidence/$Milestone-$width"
    $fixture=Join-Path $logs ('records-'+[guid]::NewGuid().ToString('N'))
    foreach($mode in '--m3-diagnostics','--verify-reload'){
        if($mode -eq '--verify-reload'){
            $primaries=@(Get-ChildItem -LiteralPath (Join-Path $fixture 'Attempts') -Filter '*.json')
            if($primaries.Count -ne 4){throw "Expected four fixture records, found $($primaries.Count)"}
            # Corrupt only this run's unique fixture records to test backup recovery.
            [IO.File]::WriteAllText($primaries[0].FullName,'{broken')
            [IO.File]::WriteAllText((Join-Path $fixture 'Attempts/unreadable.json'),'{broken')
        }
        $started=[DateTime]::UtcNow
        $log=Join-Path $logs "$width-$($mode.TrimStart('-')).log"
        # This interactive playtest needs a visible window for rendered-frame review.
        $player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -Wait -ArgumentList @(
            $mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),'--record-fault-once',
            '-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
        $file=Join-Path $out $(if($mode -eq '--verify-reload'){'reload-result.txt'}else{'result.txt'})
        $result=Get-Content -LiteralPath $file -Raw
        Write-Output "$Milestone $width $result"
        if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $file).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){
            throw "Player test failed: $log"
        }
    }
}
