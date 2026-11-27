$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$baseline=Get-Content -LiteralPath (Join-Path $project 'Docs/M11-protected-hashes.json') -Raw | ConvertFrom-Json
foreach($entry in $baseline){
    $file=Join-Path $project $entry.Path
    $actual=(Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    if($actual -ne $entry.SHA256){throw "Protected file changed: $($entry.Path)"}
}
$version=Get-Content -LiteralPath (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Raw
if($version -notmatch 'm_EditorVersion: 6000\.3\.27f1(\r?\n|$)'){throw 'Unity editor version changed'}
Write-Output "PASS $($baseline.Count) protected file hashes and Unity 6000.3.27f1 pin"
