param(
    [string]$SourceProject = 'D:/unity/project/UDT3/UDT3',
    [string]$IsolatedProject = 'D:/CodexData/temp/UDT3-WF03-C01-20261017/Project'
)
$ErrorActionPreference = 'Stop'
$sourceRoot = [IO.Path]::GetFullPath($SourceProject).TrimEnd('\','/')
$auditRoot = [IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\','/')
$expectedSource = [IO.Path]::GetFullPath('D:/unity/project/UDT3/UDT3').TrimEnd('\','/')
$expectedAudit = [IO.Path]::GetFullPath('D:/CodexData/temp/UDT3-WF03-C01-20261017/Project').TrimEnd('\','/')
if (!$sourceRoot.Equals($expectedSource,[StringComparison]::OrdinalIgnoreCase) -or
    !$auditRoot.Equals($expectedAudit,[StringComparison]::OrdinalIgnoreCase)) {
    throw 'Only the explicitly approved WF03 source and isolated target are allowed.'
}
if ($sourceRoot.Equals($auditRoot,[StringComparison]::OrdinalIgnoreCase) -or
    $auditRoot.StartsWith($sourceRoot+'\',[StringComparison]::OrdinalIgnoreCase) -or
    $sourceRoot.StartsWith($auditRoot+'\',[StringComparison]::OrdinalIgnoreCase)) {
    throw 'Production and isolated project roots must not overlap.'
}
$evidenceRoot = Join-Path $PSScriptRoot 'isolation-preparation'
$markerPath = Join-Path $auditRoot 'WF03-BASELINE-PREPARED.json'
$settingsPath = Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$resumeCopiedBaseline = $false
if (Test-Path -LiteralPath $auditRoot) {
    if (Test-Path -LiteralPath $markerPath -PathType Leaf) {
        $existing = [IO.File]::ReadAllText($settingsPath)
        if ($existing -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or
            $existing -notmatch '(?m)^  productName: WF03C01\r?$') { throw 'Existing WF03 identity differs.' }
        Write-Output 'WF03 baseline already prepared. No copy or Unity launch performed.'
        return
    }
    if (!(Test-Path -LiteralPath $auditRoot -PathType Container) -or
        (Get-ChildItem -LiteralPath $auditRoot -Force | Select-Object -First 1)) {
        $priorManifest = Join-Path $evidenceRoot 'source-manifest-before.json'
        if (!(Test-Path -LiteralPath $priorManifest -PathType Leaf) -or
            !(Test-Path -LiteralPath $settingsPath -PathType Leaf)) {
            throw 'Unrecognized nonempty WF03 target; preserve it and inspect. No deletion or overwrite performed.'
        }
        $resumeCopiedBaseline = $true
    }
}
if (Test-Path -LiteralPath (Join-Path $auditRoot 'Temp/UnityLockfile')) {
    throw 'WF03 isolated target has a lock. No lock removal is allowed.'
}
$openTarget = @(Get-CimInstance Win32_Process -Filter "Name = 'Unity.exe'" | Where-Object {
    $_.CommandLine -and $_.CommandLine.Replace('/','\').IndexOf($auditRoot,[StringComparison]::OrdinalIgnoreCase) -ge 0
})
if ($openTarget.Count) { throw 'A Unity process owns the isolated target.' }
foreach ($folder in @('Assets','Packages','ProjectSettings')) {
    if (!(Test-Path -LiteralPath (Join-Path $sourceRoot $folder) -PathType Container)) { throw "Missing source folder: $folder" }
}
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
New-Item -ItemType Directory -Path $auditRoot -Force | Out-Null
$logPath = Join-Path $evidenceRoot 'prepare-isolated.log'
$utf8 = [Text.UTF8Encoding]::new($false)
function Log([string]$message) {
    $line = [DateTime]::UtcNow.ToString('o')+' '+$message
    [IO.File]::AppendAllText($logPath,$line+[Environment]::NewLine,$utf8)
    Write-Output $message
}
function Relative([string]$path,[string]$root) { $path.Substring($root.Length+1).Replace('\','/') }
function Manifest([string]$root) {
    @(foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Get-ChildItem -LiteralPath (Join-Path $root $folder) -Recurse -File -Force |
            Sort-Object FullName | ForEach-Object {
                [pscustomobject]@{ path=(Relative $_.FullName $root); bytes=$_.Length;
                    sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
            }
    })
}
$sourceSettingsPath = Join-Path $sourceRoot 'ProjectSettings/ProjectSettings.asset'
$sourceSettingsBefore = (Get-FileHash -LiteralPath $sourceSettingsPath -Algorithm SHA256).Hash
Log ('Capture source baseline: '+$sourceRoot)
if ($resumeCopiedBaseline) {
    $before = @([IO.File]::ReadAllText((Join-Path $evidenceRoot 'source-manifest-before.json')) | ConvertFrom-Json)
    Log 'Validate the preserved baseline from the first copy. No existing copied file will be overwritten.'
} else {
    $before = @(Manifest $sourceRoot)
    [IO.File]::WriteAllText((Join-Path $evidenceRoot 'source-manifest-before.json'),
        (ConvertTo-Json -InputObject $before -Depth 6),$utf8)
    foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Log ('Copy baseline folder: '+$folder)
        Copy-Item -LiteralPath (Join-Path $sourceRoot $folder) -Destination $auditRoot -Recurse -Force
    }
}
$copied = @(Manifest $auditRoot)
$sourcePaths = @($before | Select-Object -ExpandProperty path)
$copyPaths = @($copied | Select-Object -ExpandProperty path)
$missing = @($sourcePaths | Where-Object { $_ -notin $copyPaths })
$concurrentNewFiles = @($copyPaths | Where-Object { $_ -notin $sourcePaths })
if ($missing.Count -or @($concurrentNewFiles | Where-Object { $_ -notmatch '^Assets/_UDT3/Scripts/Rework/' }).Count) {
    throw 'Baseline has missing or unexpected extra files. Preserve the copy and inspect before final synchronization.'
}
$byPath = @{}; foreach ($entry in $before) { $byPath[$entry.path]=$entry }
$drift = @($copied | Where-Object { $byPath.ContainsKey($_.path) -and $_.sha256 -ne $byPath[$_.path].sha256 })
if ($drift.Count) {
    [IO.File]::WriteAllText((Join-Path $evidenceRoot 'copy-drift.json'),(ConvertTo-Json -InputObject $drift -Depth 6),$utf8)
    throw 'Source changed during baseline copy. No Unity launch performed; inspect copy-drift.json.'
}
$settings = [IO.File]::ReadAllText($settingsPath)
if ([regex]::Matches($settings,'(?m)^  companyName:').Count -ne 1 -or
    [regex]::Matches($settings,'(?m)^  productName:').Count -ne 1) { throw 'Unexpected PlayerSettings identity layout.' }
$settings = [regex]::Replace($settings,'(?m)^  companyName:[^\r\n]*','  companyName: UDT3_AutomatedAudit')
$settings = [regex]::Replace($settings,'(?m)^  productName:[^\r\n]*','  productName: WF03C01')
[IO.File]::WriteAllText($settingsPath,$settings,$utf8)
foreach ($relative in @('Tools/CoreC01Rework_20261017','Tools/SceneUiObjects_20261008')) {
    $target = [IO.Path]::GetFullPath((Join-Path $auditRoot $relative))
    if (!$target.StartsWith($auditRoot+'\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Auxiliary directory escaped the isolated target.' }
    New-Item -ItemType Directory -Path $target -Force | Out-Null
}
$sourceSettingsAfter = (Get-FileHash -LiteralPath $sourceSettingsPath -Algorithm SHA256).Hash
if ($sourceSettingsBefore -ne $sourceSettingsAfter) { throw 'Production PlayerSettings changed during preparation; inspect without restoring it.' }
$after = @(Manifest $auditRoot)
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'isolated-manifest-after.json'),
    (ConvertTo-Json -InputObject $after -Depth 6),$utf8)
$report = [pscustomobject]@{
    status='BASELINE_PREPARED_NOT_UNITY_EXECUTED'
    sourceProject=$sourceRoot
    isolatedProject=$auditRoot
    baselineFileCount=$before.Count
    baselineByteCount=($before | Measure-Object -Property bytes -Sum).Sum
    copiedBaselineHashesMatched=$true
    concurrentNewFilesPendingFinalSync=$concurrentNewFiles
    permittedIdentityChange='ProjectSettings/ProjectSettings.asset companyName/productName only'
    companyName='UDT3_AutomatedAudit'
    productName='WF03C01'
    productionPlayerSettingsUnchanged=$true
    sourceSettingsSHA256=$sourceSettingsAfter.ToLowerInvariant()
    auxiliaryDirectories=@('Tools/CoreC01Rework_20261017','Tools/SceneUiObjects_20261008')
    sourceToolsCopied=$false
    libraryCopied=$false
    unityLaunched=$false
    finalNewFilesSynchronizationRequired=$true
    preparedAtUtc=[DateTime]::UtcNow.ToString('o')
}
$json = ConvertTo-Json -InputObject $report -Depth 6
[IO.File]::WriteAllText($markerPath,$json,$utf8)
[IO.File]::WriteAllText((Join-Path $evidenceRoot 'PREPARATION-RESULT.json'),$json,$utf8)
Log ('PASS baseline files='+$before.Count+'; identity=UDT3_AutomatedAudit/WF03C01; Unity not launched.')

