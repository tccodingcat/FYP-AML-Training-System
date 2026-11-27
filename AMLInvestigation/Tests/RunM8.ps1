param([int[]]$Widths=@(1366,1920))
& (Join-Path $PSScriptRoot 'RunM7.ps1') -Milestone M8 -Widths $Widths
