param([Parameter(Mandatory=$true)][string]$MigrationEvidence,
      [Parameter(Mandatory=$true)][string]$PromotionEvidence)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..')).TrimEnd('\','/')
$isolatedRoot = [IO.Path]::GetFullPath('D:/CodexData/temp/UDT3-W4-20261006/Project')
$summary = Get-Content -LiteralPath (Join-Path $MigrationEvidence 'runner-summary.json') -Raw | ConvertFrom-Json
if ($summary.exitCode -ne 0 -or $summary.compileErrors -ne 0 -or $summary.compileWarnings -ne 0 -or
    !$summary.allMarkersPresent -or !$summary.isolatedPromotionAccepted -or $summary.ownerSave -ne 'UNCHANGED') {
    throw 'A successful guarded W4 migration run is required.'
}
$report = Get-Content -LiteralPath (Join-Path $MigrationEvidence 'migration/core-production-migration-report.json') -Raw | ConvertFrom-Json
if ($report.status -ne 'CORE_PRODUCTION_MIGRATION_PASS' -or !$report.latestAssetsBound -or !$report.latest26RoutesPassed) {
    throw 'The actual promoted isolated references and current 26 routes must pass.'
}
if (Test-Path -LiteralPath $PromotionEvidence) { throw 'Promotion evidence must be fresh.' }
New-Item -ItemType Directory -Path $PromotionEvidence | Out-Null
$captured = @(Get-Content -LiteralPath (Join-Path $MigrationEvidence 'source-manifest-after.json') -Raw | ConvertFrom-Json)
foreach ($entry in $captured | Where-Object { $_.path -match '^(Assets|Packages|ProjectSettings)/' }) {
    if ((Get-FileHash -LiteralPath (Join-Path $repoRoot $entry.path) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $entry.sha256) {
        throw "Source changed since the successful migration run: $($entry.path)"
    }
}
$newAssets = @('Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset','Assets/_UDT3/Data/CoreEvents/C02_Phase7.asset',
    'Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Phase7PlayTest.asset','Assets/_UDT3/Data/System/LifeCoreSchedule_Phase7.asset',
    'Assets/_UDT3/Scenes/CorePhase7PlayTest.unity','Assets/_UDT3/Scenes/HalfMonthPhase7PlayTest.unity')
$paths = @(); foreach ($asset in $newAssets) { $paths += $asset; $paths += ($asset + '.meta') }
$paths += @('Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset','Assets/Scenes/Bootstrap.unity')
$preservedPaths = @('Assets/_UDT3/Data/CoreEvents/C01_Test.asset','Assets/_UDT3/Data/CoreEvents/C01_Test.asset.meta',
    'Assets/_UDT3/Data/CoreEvents/C02_Test.asset','Assets/_UDT3/Data/CoreEvents/C02_Test.asset.meta',
    'Assets/_UDT3/Scenes/HalfMonthPlanPlayTest.unity','Assets/_UDT3/Data/System/LifeCoreSchedule_Test.asset')
$preservedBefore = @($preservedPaths | ForEach-Object { (Get-FileHash -LiteralPath (Join-Path $repoRoot $_)).Hash })
$rows = @()
foreach ($relative in $paths) {
    $source = Join-Path $isolatedRoot $relative; $target = Join-Path $repoRoot $relative
    if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "Checked output missing: $relative" }
    $existing = Test-Path -LiteralPath $target
    if ($existing -and $relative -notin @('Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Test.asset','Assets/Scenes/Bootstrap.unity')) {
        throw "A new output unexpectedly exists in production: $relative"
    }
    if ($existing) {
        $backup = Join-Path $PromotionEvidence ('before/' + $relative)
        New-Item -ItemType Directory -Path (Split-Path -Parent $backup) -Force | Out-Null
        Copy-Item -LiteralPath $target -Destination $backup
    }
    $rows += [pscustomobject]@{path=$relative; existedBefore=$existing;
        sourceSha256=(Get-FileHash -LiteralPath $source).Hash.ToLowerInvariant()}
}
foreach ($row in $rows) {
    Copy-Item -LiteralPath (Join-Path $isolatedRoot $row.path) -Destination (Join-Path $repoRoot $row.path)
    if ((Get-FileHash -LiteralPath (Join-Path $repoRoot $row.path)).Hash.ToLowerInvariant() -ne $row.sourceSha256) {
        throw "Promotion copy drift: $($row.path)"
    }
}
$preservedAfter = @($preservedPaths | ForEach-Object { (Get-FileHash -LiteralPath (Join-Path $repoRoot $_)).Hash })
if (($preservedBefore -join ',') -ne ($preservedAfter -join ',')) { throw 'Historical test assets changed during promotion.' }
$receipt = [pscustomobject]@{status='PASS_CHECKED_OUTPUT_PROMOTED'; saveVersion=15; files=$rows;
    newAssets=6; newMeta=6; existingAssetsChanged=2; historicalInputsPreserved=$preservedPaths;
    migrationEvidence=$MigrationEvidence; ownerSaveAccess='NONE'; ownerPlayApproval='PENDING';
    note='Copied only verified isolated outputs. No production batch Unity was launched.'}
$receipt | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $PromotionEvidence 'promotion-receipt.json') -Encoding utf8
Write-Output 'Latest C01/C02 checked Assets and Catalog promoted; historical assets preserved.'
