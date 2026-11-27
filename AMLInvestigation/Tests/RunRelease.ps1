param([ValidateSet('M4','M5','M6')][string]$Milestone='M4')
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$logs=Join-Path (Split-Path $project) '.codex-work'
$version=(Select-String -LiteralPath (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Pattern '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value.Trim()
$editor=Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"
$log=Join-Path $logs "$Milestone-build.log"
$build=Start-Process -FilePath $editor -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
    '-batchmode','-nographics','-quit','-projectPath',('"{0}"' -f $project),
    '-executeMethod',($Milestone+'ProjectSetup.Build'),'-logFile',('"{0}"' -f $log))
if($build.ExitCode -ne 0){throw "Editor build failed. See $log"}
$exe=Join-Path $project "Builds/$Milestone/Windows/Northline-$Milestone.exe"
foreach($width in 1366,1920){
    $height=if($width -eq 1366){768}else{1080}
    $out=Join-Path $project "Docs/TestEvidence/$Milestone-$width"
    $testRoot=Join-Path $logs ("record-fixture-"+[guid]::NewGuid().ToString("N"))
    foreach($mode in '--m3-diagnostics','--verify-reload'){
        if($mode -eq '--verify-reload'){
            # Corrupt only a record generated inside this run's unique test directory.
            $primaries=@(Get-ChildItem -LiteralPath (Join-Path $testRoot 'Attempts') -Filter '*.json' | Sort-Object LastWriteTimeUtc)
            $expected=if($Milestone -eq 'M6'){4}else{2}
            if($primaries.Count -ne $expected){throw "Expected $expected fixture records; found $($primaries.Count)"}
            Set-Content -LiteralPath $primaries[0].FullName -Value '{broken'
            Set-Content -LiteralPath (Join-Path $testRoot 'Attempts/unreadable.json') -Value '{broken'
        }
        $log=Join-Path $logs "$Milestone-$width-$($mode.TrimStart('-')).log"
        $started=[DateTime]::UtcNow
        $player=Start-Process -FilePath $exe -Wait -PassThru -ArgumentList @(
            $mode,('"{0}"' -f $out),'--record-test-root',('"{0}"' -f $testRoot),'--record-fault-once',
            '-screen-width',$width,'-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
        $filename=if($mode -eq '--verify-reload'){'reload-result.txt'}else{'result.txt'}
        $file=Get-Item -LiteralPath (Join-Path $out $filename)
        $result=Get-Content -LiteralPath $file.FullName -Raw
        Write-Output "$Milestone $width $result"
        if($player.ExitCode -ne 0 -or $file.LastWriteTimeUtc -lt $started -or -not $result.StartsWith('PASS')){throw "Player test failed. See $log"}
    }
}
