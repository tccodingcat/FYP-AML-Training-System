param([switch]$SkipBuild)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$logs = Join-Path (Split-Path $project) '.codex-work'
$version = (Select-String -LiteralPath (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Pattern '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value.Trim()
$editor = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"
if (-not $SkipBuild) {
    $buildLog = Join-Path $logs 'm3-build-validation.log'
    $build = Start-Process -FilePath $editor -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
        '-batchmode','-nographics','-quit','-projectPath',('"{0}"' -f $project),
        '-executeMethod','M3ProjectSetup.Build','-logFile',('"{0}"' -f $buildLog))
    if ($build.ExitCode -ne 0) { throw "Unity build failed. See $buildLog" }
}
$exe = Join-Path $project 'Builds/M3.2/Windows/AMLInvestigation-M3.2.exe'
foreach ($width in 1366,1920) {
    $height = if ($width -eq 1366) { 768 } else { 1080 }
    $out = Join-Path $project "Docs/TestEvidence/M3.2-$width"
    $log = Join-Path $logs "m3.2-player-$width.log"
    $player = Start-Process -FilePath $exe -Wait -PassThru -ArgumentList @(
        '--m3-diagnostics',('"{0}"' -f $out),'-screen-width',$width,
        '-screen-height',$height,'-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
    $result = Get-Content -LiteralPath (Join-Path $out 'result.txt') -Raw
    Write-Output $result
    if ($player.ExitCode -ne 0 -or -not $result.StartsWith('PASS')) { throw "M3 verification failed. See $log" }
}
