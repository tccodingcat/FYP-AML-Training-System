$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$entries=Get-Content -LiteralPath (Join-Path $project 'Docs/M12-protected-hashes.json') -Raw | ConvertFrom-Json
foreach($entry in $entries){if((Get-FileHash -LiteralPath (Join-Path $project $entry.Path) -Algorithm SHA256).Hash -ne $entry.SHA256){throw "Protected file changed: $($entry.Path)"}}
if((Get-Content -LiteralPath (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Raw) -notmatch 'm_EditorVersion: 6000\.3\.27f1(\r?\n|$)'){throw 'Editor version changed'}
Write-Output "PASS $($entries.Count) M12 protected hashes and Unity pin"
