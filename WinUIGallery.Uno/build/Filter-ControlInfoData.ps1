<#
  Produces a filtered copy of ControlInfoData.json with the excluded sample UniqueIds
  removed (and the upstream file left untouched). Used by build/ControlInfoData.targets
  to feed both the NavigationPageMappings source generator and the runtime.
#>
param(
    [Parameter(Mandatory = $true)][string]$InputPath,
    [Parameter(Mandatory = $true)][string]$OutputPath,
    [string]$ExcludedIds = ""
)

$ErrorActionPreference = "Stop"

$excluded = @{}
foreach ($id in ($ExcludedIds -split '[;\r\n]')) {
    $t = $id.Trim()
    if ($t) { $excluded[$t] = $true }
}

$json = Get-Content -Raw -LiteralPath $InputPath | ConvertFrom-Json

foreach ($group in $json.Groups) {
    if ($null -ne $group.Items) {
        $group.Items = @($group.Items | Where-Object { -not $excluded.ContainsKey([string]$_.UniqueId) })
    }
}

$dir = Split-Path -Parent $OutputPath
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }

$json | ConvertTo-Json -Depth 100 | Set-Content -LiteralPath $OutputPath -Encoding utf8
Write-Host "Filtered ControlInfoData -> $OutputPath (excluded: $($excluded.Count))"
