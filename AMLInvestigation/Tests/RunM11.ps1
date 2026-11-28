param([int[]]$Widths=@(1366,1920),[switch]$MotionOn)
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$exe=Join-Path $project 'Builds/M11/Windows/Northline-M11.exe'
$logs=Join-Path $project 'Temp/M11-tests/player'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
foreach($width in $Widths){
    $height=if($width -eq 1366){768}else{1080}
    $out=Join-Path $project "Docs/TestEvidence/M11-$width"
    if($MotionOn){$out=Join-Path $out 'MotionOn'}
    $fixture=Join-Path $logs ('workflow-'+[guid]::NewGuid().ToString('N'))
    $mainOut=$out
    foreach($pass in 'workflow','reload','recovery'){
        $mode=if($pass -eq 'workflow'){'--m9-diagnostics'}else{'--m9-reload'}
        $out=$mainOut
        if($pass -eq 'recovery'){
            $out=Join-Path $mainOut 'Recovery'
            New-Item -ItemType Directory -Force -Path $out | Out-Null
            Copy-Item -LiteralPath (Join-Path $mainOut 'expected-attempt.txt') -Destination (Join-Path $out 'expected-attempt.txt') -Force
            $auto=@(Get-ChildItem -LiteralPath (Join-Path $fixture 'Saves') -Filter 'autosave.json' -Recurse)
            if($auto.Count -ne 1){throw 'Expected exactly one fixture Autosave'}
            Copy-Item -LiteralPath $auto[0].FullName -Destination ($auto[0].FullName+'.bak') -Force
            $sha=[Security.Cryptography.SHA256]::Create()
            try{[IO.File]::WriteAllText((Join-Path $out 'expected-recovery-auto.sha'),[Convert]::ToBase64String($sha.ComputeHash([IO.File]::ReadAllBytes($auto[0].FullName))))}finally{$sha.Dispose()}
            [IO.File]::WriteAllText($auto[0].FullName,'{broken')
            $index=@(Get-ChildItem -LiteralPath (Join-Path $fixture 'SaveSlots') -Filter '*.json')
            if($index.Count -ne 1){throw 'Expected one fixture slot index'}
            [IO.File]::WriteAllText($index[0].FullName,'{broken')
        }
        $started=[DateTime]::UtcNow
        $log=Join-Path $logs "$width-$MotionOn-$pass.log"
        $playerArgs=@(
            $mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $fixture),
            '-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
        if($MotionOn){$playerArgs+='--m11-motion-on'}
        if($pass -eq 'recovery'){$playerArgs+='--m11-recovery'}
        $player=Start-Process -FilePath $exe -WindowStyle Normal -PassThru -Wait -ArgumentList $playerArgs
        $file=Join-Path $out $(if($mode -eq '--m9-reload'){'reload-result.txt'}else{'result.txt'})
        $result=Get-Content -LiteralPath $file -Raw
        Write-Output "M11 $width motion=$MotionOn $pass $result"
        if($player.ExitCode -ne 0 -or (Get-Item -LiteralPath $file).LastWriteTimeUtc -lt $started -or !$result.StartsWith('PASS')){throw "M11 player failed: $log"}
        if(!$result.Trim().EndsWith("${width}x${height}")){throw "Native render size differs from requested ${width}x${height}: $result"}
    }
}
