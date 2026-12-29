[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Player,
    [Parameter(Mandatory)] [string]$ResultDirectory
)
$ErrorActionPreference = 'Stop'
$Player = (Resolve-Path -LiteralPath $Player).Path
$dir = Split-Path -Parent $Player
$boot = Join-Path $dir (([IO.Path]::GetFileNameWithoutExtension($Player)) + '_Data/boot.config')
if (Select-String -LiteralPath $boot -Pattern '^profiler-enable=1$') {
    throw 'Select the Windows release player, not a profiling build.'
}
if (Test-Path -LiteralPath $ResultDirectory) {
    throw 'Choose a new result directory for each series.'
}
$results = (New-Item -ItemType Directory -Path $ResultDirectory).FullName
$columns = 'marker','utc','build_guid','startup_ms','preAlpha_ms','vsync_menu','vsync_game','width','height','quality','refresh_hz','graphics_api','msaa','shadow_distance'
$rows = foreach ($i in 0..3) {
    $log = Join-Path $results "run-$i.log"
    $arguments = @('-measureLoadTimes', '-force-d3d12', '-logFile', ('"' + $log + '"'))
    $process = Start-Process -FilePath $Player -ArgumentList $arguments -WorkingDirectory $dir -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(90000)) {
        throw "Run $i timed out. Inspect $log and the player process $($process.Id)."
    }
    $lines = @(Select-String -LiteralPath $log -Pattern '^RELEASE_TIMINGS;' | ForEach-Object { $_.Line })
    if ($process.ExitCode -ne 0 -or $lines.Count -ne 1) {
        throw "Run $i failed. Inspect $log."
    }
    $row = $lines[0] | ConvertFrom-Csv -Delimiter ';' -Header $columns
    if ($row.vsync_menu -ne '1' -or $row.vsync_game -ne '1' -or
        [double]$row.startup_ms -le 0 -or [double]$row.preAlpha_ms -le 0) {
        throw "Invalid timing or VSync in $log."
    }
    $config = $row.build_guid,$row.width,$row.height,$row.quality,$row.refresh_hz,$row.graphics_api,$row.msaa,$row.shadow_distance -join ';'
    if ($i -eq 0) { $initialConfig = $config }
    if ($config -ne $initialConfig) { throw "Player settings changed in $log." }
    Write-Host "Run $i (0 = warm-up): $($row.startup_ms) ms, $($row.preAlpha_ms) ms."
    $row | Select-Object @{n='run';e={$i}},@{n='included';e={ [int]($i -gt 0) }},* -ExcludeProperty marker
    if ($i -lt 3) { Start-Sleep -Seconds 2 }
}
$rows | Export-Csv -LiteralPath (Join-Path $results 'timings.csv') -Encoding UTF8 -Delimiter ';' -NoTypeInformation
$rows | Format-Table run,included,startup_ms,preAlpha_ms,width,height,quality,refresh_hz,graphics_api
