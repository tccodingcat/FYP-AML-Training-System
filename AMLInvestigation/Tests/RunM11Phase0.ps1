param([int[]]$Widths=@(1366,1920))
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$exe=Join-Path $project 'Builds/M10/Windows/Northline-M10.exe'
$logs=Join-Path $project 'Temp/M11-tests/phase0'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
foreach($width in $Widths){
    $height=if($width -eq 1366){768}else{1080}
    $out=Join-Path $project "Docs/TestEvidence/M11-phase0-$width"
    $fixture=Join-Path $logs ('baseline-'+[guid]::NewGuid().ToString('N'))
    foreach($mode in '--m9-diagnostics','--m9-reload'){
        if($mode -eq '--m9-reload'){
            $autos=@(Get-ChildItem -LiteralPath (Join-Path $fixture 'Saves') -Filter 'autosave.json' -Recurse)
            if($autos.Count -ne 1){throw 'Expected one fixture Autosave'}
            Copy-Item -LiteralPath $autos[0].FullName -Destination ($autos[0].FullName+'.bak') -Force
            [IO.File]::WriteAllText($autos[0].FullName,'{broken')
        }
        $started=[DateTime]::UtcNow
        $log=Join-Path $logs "$width-$($mode.TrimStart('-')).log"
        $player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -Wait -ArgumentList @(
            $mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),
            '-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
        $file=Join-Path $out $(if($mode -eq '--m9-reload'){'reload-result.txt'}else{'result.txt'})
        $result=Get-Content -LiteralPath $file -Raw
        Write-Output "M10 baseline $width $result"
        if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $file).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){throw "Baseline player failed: $log"}
        if(!$result.Trim().EndsWith("${width}x${height}")){throw "Native render size differs from requested ${width}x${height}: $result"}
    }
}
