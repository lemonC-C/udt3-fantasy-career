param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe',
    [Parameter(Mandatory=$true)][string]$EvidenceDirectory,
    [string]$IsolatedProject = 'D:/CodexData/temp/UDT3-SeedCalendar-Retry-20261006/Project'
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..')).TrimEnd('\','/')
$auditRoot = [IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\','/')
$allowedAuditRoot = [IO.Path]::GetFullPath('D:/CodexData/temp/UDT3-SeedCalendar-Retry-20261006/Project').TrimEnd('\','/')
if (!$auditRoot.Equals($allowedAuditRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Core Production Migration audits may only reuse the dedicated UDT3-SeedCalendar-Retry-20261006 isolated project.'
}
if ($auditRoot.Equals($repoRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $auditRoot.StartsWith($repoRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or
    $repoRoot.StartsWith($auditRoot + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Core Production Migration audit and production paths must not overlap.'
}
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) { throw 'Unity Editor executable not found.' }
$settingsPath = Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$priorSettings = [IO.File]::ReadAllText($settingsPath)
if ($priorSettings -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or
    $priorSettings -notmatch '(?m)^  productName: C02ResponsibilityConfirm\r?$') {
    throw 'Unexpected isolated-project identity.'
}
if (Test-Path -LiteralPath (Join-Path $auditRoot 'Temp/UnityLockfile')) {
    throw 'Isolated project is open or has an unresolved lock. No lock will be removed.'
}
$openAuditProcess = Get-CimInstance Win32_Process -Filter "Name = 'Unity.exe'" | Where-Object {
    $_.CommandLine -and ($_.CommandLine.Replace('/','\').IndexOf($auditRoot, [StringComparison]::OrdinalIgnoreCase) -ge 0)
}
if ($openAuditProcess) { throw 'A Unity process still owns this isolated project.' }
$evidenceRoot = [IO.Path]::GetFullPath($EvidenceDirectory).TrimEnd('\','/')
if ($evidenceRoot.Equals($auditRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $evidenceRoot.StartsWith($auditRoot + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Evidence must remain outside the isolated project.'
}
if ($evidenceRoot.Equals($repoRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $evidenceRoot.StartsWith((Join-Path $repoRoot 'Assets') + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Evidence cannot overwrite the production root or Assets.'
}
if (Test-Path -LiteralPath $evidenceRoot) {
    if (!(Test-Path -LiteralPath $evidenceRoot -PathType Container) -or
        (Get-ChildItem -LiteralPath $evidenceRoot -Force | Select-Object -First 1)) {
        throw 'Use a fresh evidence directory; previous evidence must be preserved.'
    }
}
$preparationRelativeRoot = 'Tools/CoreCanonStaging_20261006'
$inputRelativePaths = @('Tools/RegistryValidation_20261006/canon-source-ledger.json',
    'Tools/RegistryValidation_20261006/semantic-targets.json',
    "$preparationRelativeRoot/canon-source-ledger.json", "$preparationRelativeRoot/staging-manifest.json",
    "$preparationRelativeRoot/source-recovery.json", "$preparationRelativeRoot/exact-wiring-review.json",
    "$preparationRelativeRoot/SOURCE-INTEGRITY-VERIFICATION.json")
$preparationManifest = [IO.File]::ReadAllText((Join-Path $repoRoot "$preparationRelativeRoot/staging-manifest.json")) | ConvertFrom-Json
$integrity = [IO.File]::ReadAllText((Join-Path $repoRoot "$preparationRelativeRoot/SOURCE-INTEGRITY-VERIFICATION.json")) | ConvertFrom-Json
if ($integrity.status -ne 'PASS') { throw 'Source integrity must pass before the isolated preparation check.' }
foreach ($source in $preparationManifest.sources) {
    if (![IO.Path]::IsPathRooted($source.path)) { $inputRelativePaths += $source.path }
}
$recovery = [IO.File]::ReadAllText((Join-Path $repoRoot "$preparationRelativeRoot/source-recovery.json")) | ConvertFrom-Json
foreach ($source in $recovery.sources) {
    if (![string]::IsNullOrWhiteSpace($source.cachePath)) { $inputRelativePaths += $source.cachePath }
}
$candidateRoot = 'Tools/CoreC01Phase7_20261006'
$c02Root = 'Tools/CoreC02Phase7_20261006'
$c02Manifest = [IO.File]::ReadAllText((Join-Path $repoRoot "$c02Root/candidate-manifest.json")) | ConvertFrom-Json
$adoption = [IO.File]::ReadAllText((Join-Path $repoRoot "$c02Root/adoption1.json")) | ConvertFrom-Json
if ($adoption.status -ne 'OwnerApprovedCurrent' -or $adoption.exactIdCount -ne 1) {
    throw 'C02 exact one-ID Owner adoption must be present.'
}
$c02Files = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot $c02Root) -Recurse -File | Where-Object {
    $_.FullName -notmatch '[\\/]audit-[0-9]+[\\/]' -and $_.FullName -notmatch '[\\/]notion-(before|after|runtime-before|runtime-after)[\\/]'
} | ForEach-Object { $_.FullName.Substring($repoRoot.Length + 1).Replace('\','/') })
$inputRelativePaths += $c02Files
foreach ($source in $c02Manifest.sources) {
    if (![IO.Path]::IsPathRooted($source.path)) { $inputRelativePaths += $source.path }
}
$candidateManifest = [IO.File]::ReadAllText((Join-Path $repoRoot "$candidateRoot/candidate-manifest.json")) | ConvertFrom-Json
$candidateRelativeFiles = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot $candidateRoot) -Recurse -File | Where-Object {
    $_.FullName -notmatch '[\\/]audit-[0-9]+[\\/]' -and $_.FullName -notmatch '[\\/]notion-(before|after)[\\/]'
} | ForEach-Object { $_.FullName.Substring($repoRoot.Length + 1).Replace('\','/') })
$inputRelativePaths += $candidateRelativeFiles
foreach ($source in $candidateManifest.sources) {
    if (![IO.Path]::IsPathRooted($source.path)) { $inputRelativePaths += $source.path }
}
$inputRelativePaths += 'Tools/Run-CoreC02Phase7Audit.ps1'
$w4Files = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'Tools/CoreProductionMigration_20261006') -Recurse -File | Where-Object {
    $_.FullName -notmatch '[\\/]audit-[0-9]+[\\/]' -and $_.FullName -notmatch '[\\/]notion-'
} | ForEach-Object { $_.FullName.Substring($repoRoot.Length + 1).Replace('\','/') })
$inputRelativePaths += $w4Files
$inputRelativePaths += 'Tools/Run-CoreProductionMigrationAudit.ps1'
$inputRelativePaths += 'Tools/CoreProductionPlay_20261006/Run-CoreProductionPlayAudit.ps1'

$inputRelativePaths += @('Tools/CoreSeedCalendar_20261006/calendar-id-evidence.json','Tools/CoreSeedCalendar_20261006/canon-sources.json')
$inputRelativePaths = @($inputRelativePaths | Sort-Object -Unique)
foreach ($relative in $inputRelativePaths) {
    if (!(Test-Path -LiteralPath (Join-Path $repoRoot $relative) -PathType Leaf)) {
        throw "Preparation input is missing: $relative"
    }
}
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
$logPath = Join-Path $evidenceRoot 'core-production-play.log'
$productionSettings = [IO.File]::ReadAllText((Join-Path $repoRoot 'ProjectSettings/ProjectSettings.asset'))
$company = [regex]::Match($productionSettings, '(?m)^  companyName: ([^\r\n]+)').Groups[1].Value.Trim('"')
$product = [regex]::Match($productionSettings, '(?m)^  productName: ([^\r\n]+)').Groups[1].Value.Trim('"')
foreach ($segment in @($company,$product)) {
    if ([string]::IsNullOrWhiteSpace($segment) -or $segment -in @('.','..') -or
        $segment.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) {
        throw 'Unexpected company or product save-path segment.'
    }
}
$localLow = Join-Path (Split-Path -Parent ([Environment]::GetFolderPath('LocalApplicationData'))) 'LocalLow'
$ownerSaveRoot = Join-Path (Join-Path $localLow $company) $product
function Get-SaveFingerprint([string]$folder) {
    if (!(Test-Path -LiteralPath $folder)) { return 'ABSENT' }
    $lines = foreach ($file in Get-ChildItem -LiteralPath $folder -Recurse -File | Where-Object {
        $_.Name -match '\.json(?:\.(?:bak|tmp))?$'
    } | Sort-Object FullName) {
        $relative = $file.FullName.Substring($folder.Length)
        $relative + '|' + $file.LastWriteTimeUtc.Ticks + '|' + (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    }
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return [Convert]::ToBase64String($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes(($lines -join "`n")))) }
    finally { $sha.Dispose() }
}
function Get-SourceManifest {
    $files = foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Get-ChildItem -LiteralPath (Join-Path $repoRoot $folder) -Recurse -File -Force
    }
    $files += foreach ($relative in $inputRelativePaths) { Get-Item -LiteralPath (Join-Path $repoRoot $relative) }
    $ledger = [IO.File]::ReadAllText((Join-Path $repoRoot 'Tools/RegistryValidation_20261006/canon-source-ledger.json')) | ConvertFrom-Json
    $dependencyItems = @()
    foreach ($propertyName in @('SourceInputs','sourceInputs')) {
        $property = $ledger.PSObject.Properties[$propertyName]
        if ($null -ne $property) { $dependencyItems += @($property.Value) }
    }
    foreach ($dependency in $dependencyItems) {
        $dependencyPath = if ($dependency -is [string]) { $dependency } else { $dependency.path }
        if ([string]::IsNullOrWhiteSpace($dependencyPath)) { continue }
        if (![IO.Path]::IsPathRooted($dependencyPath)) { $dependencyPath = Join-Path $repoRoot $dependencyPath }
        if (!(Test-Path -LiteralPath $dependencyPath -PathType Leaf)) { throw "Registry source dependency is missing: $dependencyPath" }
        $files += Get-Item -LiteralPath $dependencyPath
    }
    foreach ($source in @($candidateManifest.sources) + @($c02Manifest.sources)) {
        $dependencyPath = if ([IO.Path]::IsPathRooted($source.path)) { $source.path } else { Join-Path $repoRoot $source.path }
        if (!(Test-Path -LiteralPath $dependencyPath -PathType Leaf)) { throw "Candidate evidence source missing: $dependencyPath" }
        $files += Get-Item -LiteralPath $dependencyPath
    }
    @($files | Sort-Object FullName -Unique | ForEach-Object {
        $relativePath = if ($_.FullName.StartsWith($repoRoot + '\', [StringComparison]::OrdinalIgnoreCase)) {
            $_.FullName.Substring($repoRoot.Length + 1).Replace('\','/')
        } else { $_.FullName.Replace('\','/') }
        [pscustomobject]@{ path=$relativePath; bytes=$_.Length;
            sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
    })
}
$ownerBefore = Get-SaveFingerprint $ownerSaveRoot
$sourceBefore = @(Get-SourceManifest)
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'source-manifest-before.json'),
    (ConvertTo-Json -InputObject $sourceBefore -Depth 5), [Text.UTF8Encoding]::new($false))
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'owner-save-fingerprint-before.txt'), $ownerBefore, [Text.UTF8Encoding]::new($false))
$taskProcess = $null
$exitCode = $null
$runFailure = $null
try {
    foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditRoot -Recurse -Force
    }
    $settings = [IO.File]::ReadAllText($settingsPath)
    if ([regex]::Matches($settings, '(?m)^  companyName:').Count -ne 1 -or
        [regex]::Matches($settings, '(?m)^  productName:').Count -ne 1) {
        throw 'Cannot isolate copied PlayerSettings.'
    }
    $settings = [regex]::Replace($settings, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
    $settings = [regex]::Replace($settings, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
    [IO.File]::WriteAllText($settingsPath, $settings, [Text.UTF8Encoding]::new($false))
    foreach ($relative in $inputRelativePaths) {
        $isolatedInputPath = Join-Path $auditRoot $relative
        New-Item -ItemType Directory -Path (Split-Path -Parent $isolatedInputPath) -Force | Out-Null
        Copy-Item -LiteralPath (Join-Path $repoRoot $relative) -Destination $isolatedInputPath -Force
    }
    # Merge-copy never deletes files. Reject shadow files or copy drift before launching Unity.
    $expectedRelativePaths = @($sourceBefore | Where-Object {
        $_.path -match '^(Assets|Packages|ProjectSettings)/'
    } | Select-Object -ExpandProperty path)
    $isolatedRelativePaths = @(foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Get-ChildItem -LiteralPath (Join-Path $auditRoot $folder) -Recurse -File -Force | ForEach-Object {
            $_.FullName.Substring($auditRoot.Length + 1).Replace('\','/')
        }
    })
    $pathDifferences = @(Compare-Object -ReferenceObject $expectedRelativePaths -DifferenceObject $isolatedRelativePaths)
    if ($pathDifferences.Count -ne 0) { throw 'Isolated Assets/Packages/ProjectSettings contains missing or extra files; no files were deleted.' }
    foreach ($entry in $sourceBefore | Where-Object {
        $_.path -match '^(Assets|Packages|ProjectSettings)/' -or $inputRelativePaths -contains $_.path
    }) {
        if ($entry.path -eq 'ProjectSettings/ProjectSettings.asset') { continue }
        $copiedHash = (Get-FileHash -LiteralPath (Join-Path $auditRoot $entry.path) -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($copiedHash -ne $entry.sha256) { throw "Isolated copy differs from captured source: $($entry.path)" }
    }
    # Both caller and callee keep exact company/product/path guards. Rendering requires graphics.
    # The Editor audit exits itself after real Play sessions; -quit and -nographics are intentionally absent.
    $isolatedBefore = @(foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Get-ChildItem -LiteralPath (Join-Path $auditRoot $folder) -Recurse -File -Force | Sort-Object FullName | ForEach-Object {
            [pscustomobject]@{ path=$_.FullName.Substring($auditRoot.Length + 1).Replace('\','/'); bytes=$_.Length;
                sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
        }
    })
    [IO.File]::WriteAllText((Join-Path $evidenceRoot 'isolated-manifest-before.json'),
        (ConvertTo-Json -InputObject $isolatedBefore -Depth 5), [Text.UTF8Encoding]::new($false))
    $argsList = @('-batchmode','-projectPath',('"'+$auditRoot+'"'),
        '-executeMethod','UDT3.EditorTools.CoreProductionPlayModeAudit.Execute',
        '-udtSeedCalendarAudit','-corePlayEvidenceDirectory',('"'+(Join-Path $evidenceRoot 'graphical')+'"'),'-logFile',('"'+$logPath+'"'))
    $taskProcess = Start-Process -FilePath $UnityEditor -ArgumentList $argsList -WindowStyle Hidden -PassThru
    if (!$taskProcess.WaitForExit(900000)) {
        Stop-Process -Id $taskProcess.Id
        throw 'Core Production graphical audit timed out. Only the process launched by this runner was stopped.'
    }
    $taskProcess.Refresh()
    $exitCode = $taskProcess.ExitCode
} catch {
    $runFailure = $_.Exception.Message
} finally {
    $ownerAfter = Get-SaveFingerprint $ownerSaveRoot
    $sourceAfter = @(Get-SourceManifest)
    [IO.File]::WriteAllText((Join-Path $evidenceRoot 'source-manifest-after.json'),
        (ConvertTo-Json -InputObject $sourceAfter -Depth 5), [Text.UTF8Encoding]::new($false))
    [IO.File]::WriteAllText((Join-Path $evidenceRoot 'owner-save-fingerprint-after.txt'), $ownerAfter, [Text.UTF8Encoding]::new($false))
    Set-Content -LiteralPath (Join-Path $evidenceRoot 'play-exit-code.txt') -Value "$exitCode" -Encoding UTF8
}
if ($ownerBefore -ne $ownerAfter) {
    throw 'Owner save fingerprint changed; inspect without restoring or overwriting it.'
}
$sourceBeforeJson = ConvertTo-Json -InputObject $sourceBefore -Depth 5 -Compress
$sourceAfterJson = ConvertTo-Json -InputObject $sourceAfter -Depth 5 -Compress
if ($sourceBeforeJson -ne $sourceAfterJson) { throw 'Production source or Preparation inputs changed during the isolated audit.' }
Set-Content -LiteralPath (Join-Path $evidenceRoot 'owner-save-fingerprint.txt') -Value ('UNCHANGED ' + $ownerAfter) -Encoding UTF8
Set-Content -LiteralPath (Join-Path $evidenceRoot 'production-source-fingerprint.txt') -Value 'UNCHANGED' -Encoding UTF8
if ($runFailure) { throw $runFailure }
if (!(Test-Path -LiteralPath $logPath -PathType Leaf)) { throw 'Unity did not create the Core Production graphical audit log.' }
$log = [IO.File]::ReadAllText($logPath)
$compileErrors = [regex]::Matches($log, 'error CS\d+').Count
$compileWarnings = [regex]::Matches($log, 'warning CS\d+').Count
$markers = @('CORE PRODUCTION PLAY AUDIT PASS')
$markerMissing = @($markers | Where-Object { !$log.Contains($_) })
$reportPath = Join-Path $evidenceRoot 'graphical/core-production-play-report.json'
$report = if (Test-Path -LiteralPath $reportPath -PathType Leaf) {
    [IO.File]::ReadAllText($reportPath) | ConvertFrom-Json
} else { $null }
$isolatedAfter = @(foreach ($folder in @('Assets','Packages','ProjectSettings')) {
    Get-ChildItem -LiteralPath (Join-Path $auditRoot $folder) -Recurse -File -Force | Sort-Object FullName | ForEach-Object {
        [pscustomobject]@{ path=$_.FullName.Substring($auditRoot.Length + 1).Replace('\','/'); bytes=$_.Length;
            sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
    }
})
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'isolated-manifest-after.json'),
    (ConvertTo-Json -InputObject $isolatedAfter -Depth 5), [Text.UTF8Encoding]::new($false))
$isolatedSourceUnchanged = (ConvertTo-Json -InputObject $isolatedBefore -Depth 5 -Compress) -eq
    (ConvertTo-Json -InputObject $isolatedAfter -Depth 5 -Compress)
$summary = [pscustomobject]@{ exitCode=$exitCode; compileErrors=$compileErrors; compileWarnings=$compileWarnings;
    allMarkersPresent=($markerMissing.Count -eq 0); graphicalReport=$report;
    ownerSave='UNCHANGED'; productionSource='UNCHANGED'; isolatedSourceUnchanged=$isolatedSourceUnchanged;
    ownerPlayApproval='PENDING'; sourceProtectionFileCount=$sourceBefore.Count;
    note='Real rendered Core scenes, synthetic current-content view routes, and actual life/Core return were audited. Owner approval and physical-device subjective review remain pending.' }
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'runner-summary.json'),
    (ConvertTo-Json -InputObject $summary -Depth 20), [Text.UTF8Encoding]::new($false))
if ($null -eq $report -or $report.status -ne 'PASS_PLAYTEST_READY_OWNER_APPROVAL_PENDING' -or $exitCode -ne 0 -or
    $compileErrors -ne 0 -or $compileWarnings -ne 0 -or !$isolatedSourceUnchanged -or
    $log -match 'CORE PRODUCTION PLAY AUDIT FAIL' -or $markerMissing.Count -ne 0 -or
    @($report.routes).Count -ne 26 -or @($report.captures).Count -ne 18 -or $report.ownerPlayApproval -ne 'PENDING_OWNER_PLAY') {
    throw "Core Production graphical audit failed: exit=$exitCode errors=$compileErrors warnings=$compileWarnings isolatedUnchanged=$isolatedSourceUnchanged missing=$($markerMissing -join ','). See $logPath"
}
foreach ($marker in $markers) { Select-String -LiteralPath $logPath -SimpleMatch $marker | ForEach-Object { $_.Line } }
Write-Output "Current Core graphical audit passed. Owner play approval remains pending. Evidence: $evidenceRoot"
