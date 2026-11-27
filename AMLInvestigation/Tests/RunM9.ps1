param([int[]]$Widths=@(1366,1920),[ValidateSet('M9','M10')][string]$Milestone='M9')
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$exe=Join-Path $project "Builds/$Milestone/Windows/Northline-$Milestone.exe"
$logs=Join-Path $project "Temp/$Milestone-tests"
New-Item -ItemType Directory -Force -Path $logs | Out-Null
foreach($width in $Widths){
    $height=if($width -eq 1366){768}else{1080}
    $out=Join-Path $project "Docs/TestEvidence/$Milestone-$width"
    $fixture=Join-Path $logs ('saves-'+[guid]::NewGuid().ToString('N'))
    foreach($mode in '--m9-diagnostics','--m9-reload'){
        if($mode -eq '--m9-reload'){
            $autos=@(Get-ChildItem -LiteralPath (Join-Path $fixture 'Saves') -Filter 'autosave.json' -Recurse)
            if($autos.Count -ne 1){throw 'Expected one autosave'}
            $auto=$autos[0].FullName
            # This run owns this fixture; force a primary-file recovery on restart.
            Copy-Item -LiteralPath $auto -Destination ($auto+'.bak') -Force
            [IO.File]::WriteAllText($auto,'{broken')
        }
        $started=[DateTime]::UtcNow
        $log=Join-Path $logs "$width-$($mode.TrimStart('-')).log"
        # A visible player is required for actual rendered screenshots.
        $player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -Wait -ArgumentList @(
            $mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),
            '-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
        $file=Join-Path $out $(if($mode -eq '--m9-reload'){'reload-result.txt'}else{'result.txt'})
        $result=Get-Content -LiteralPath $file -Raw
        Write-Output "$Milestone $width $result"
        if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $file).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){
            throw "Player test failed: $log"
        }
    }
}
