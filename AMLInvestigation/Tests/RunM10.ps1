param([int[]]$Widths=@(1366,1920))
& (Join-Path $PSScriptRoot 'RunM9.ps1') -Milestone M10 -Widths $Widths
