param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe',
    [ValidateSet('foundation','play')][string]$Phase = 'foundation',
    [Parameter(Mandatory=$true)][string]$EvidenceDirectory,
    [string]$IsolatedProject = 'D:/CodexData/temp/UDT3-STAGE1-20261004/Project'
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot)).TrimEnd('\','/')
$auditRoot = [IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\','/')
$allowedAuditRoot = [IO.Path]::GetFullPath('D:/CodexData/temp/UDT3-STAGE1-20261004/Project').TrimEnd('\','/')
if (!$auditRoot.Equals($allowedAuditRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Combat audits may only reuse the existing UDT3-STAGE1-20261004 isolated project.'
}
if ($auditRoot.Equals($repoRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $auditRoot.StartsWith($repoRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or
    $repoRoot.StartsWith($auditRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Audit must use a separate project.' }
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) { throw 'Unity Editor executable not found.' }
$settingsPath = Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$priorSettings = [IO.File]::ReadAllText($settingsPath)
if ($priorSettings -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or
    $priorSettings -notmatch '(?m)^  productName: C02ResponsibilityConfirm\r?$') { throw 'Unexpected isolated-project identity.' }
if (Test-Path -LiteralPath (Join-Path $auditRoot 'Temp/UnityLockfile')) { throw 'Isolated project is open or has an unresolved lock. No lock will be removed.' }
$openAuditProcess = Get-CimInstance Win32_Process -Filter "Name = 'Unity.exe'" | Where-Object {
    $_.CommandLine -and ($_.CommandLine.Replace('/','\').IndexOf($auditRoot, [StringComparison]::OrdinalIgnoreCase) -ge 0)
}
if ($openAuditProcess) { throw 'A Unity process still owns this isolated project.' }
$evidenceRoot = [IO.Path]::GetFullPath($EvidenceDirectory).TrimEnd('\','/')
if ($evidenceRoot.Equals($auditRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $evidenceRoot.StartsWith($auditRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Evidence must remain outside the disposable project.' }
$logPath = Join-Path $evidenceRoot ('combat-t01-' + $Phase + '.log')
$screensPath = Join-Path $evidenceRoot 'screenshots'
if (Test-Path -LiteralPath $logPath) { throw 'Use a new evidence directory; preserve previous logs.' }
if ((Test-Path -LiteralPath $screensPath) -and (Get-ChildItem -LiteralPath $screensPath -Force | Select-Object -First 1)) { throw 'Screenshot evidence directory must be fresh.' }
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null

# Fingerprint production saves as well as the in-Editor isolated-slot checks.
# Read-only: no save fixture or restore operation touches the Owner's directory.
$productionSettings = [IO.File]::ReadAllText((Join-Path $repoRoot 'ProjectSettings/ProjectSettings.asset'))
$company = [regex]::Match($productionSettings, '(?m)^  companyName: ([^\r\n]+)').Groups[1].Value.Trim('"')
$product = [regex]::Match($productionSettings, '(?m)^  productName: ([^\r\n]+)').Groups[1].Value.Trim('"')
foreach ($segment in @($company,$product)) {
    if ([string]::IsNullOrWhiteSpace($segment) -or $segment -in @('.','..') -or $segment.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) {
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
$ownerBefore = Get-SaveFingerprint $ownerSaveRoot
foreach ($folder in @('Assets','Packages','ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditRoot -Recurse -Force
}
$settings = [IO.File]::ReadAllText($settingsPath)
$settings = [regex]::Replace($settings, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settings = [regex]::Replace($settings, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[IO.File]::WriteAllText($settingsPath, $settings, [Text.UTF8Encoding]::new($false))
$method = if ($Phase -eq 'play') { 'UDT3.EditorTools.MemoryCombatPlayAudit.Execute' } else { 'UDT3.EditorTools.MemoryCombatRuleAudit.Execute' }
$marker = if ($Phase -eq 'play') { 'MEMORY COMBAT PLAY AUDIT PASS' } else { 'MEMORY COMBAT RULE AUDIT PASS' }
$argsList = @('-batchmode','-projectPath',('"'+$auditRoot+'"'),'-executeMethod',$method,'-logFile',('"'+$logPath+'"'))
if ($Phase -eq 'foundation') { $argsList += @('-nographics','-quit') }
else { $argsList += @('-combatScreenshots',('"'+$screensPath+'"')) }
$taskProcess = Start-Process -FilePath $UnityEditor -ArgumentList $argsList -WindowStyle Hidden -PassThru
if (!$taskProcess.WaitForExit(900000)) {
    Stop-Process -Id $taskProcess.Id
    throw 'Combat audit timed out. Only the process launched by this runner was stopped.'
}
$taskProcess.Refresh()
$exitCode = $taskProcess.ExitCode
Set-Content -LiteralPath (Join-Path $evidenceRoot ('combat-t01-'+$Phase+'-exit-code.txt')) -Value $exitCode -Encoding UTF8
$ownerAfter = Get-SaveFingerprint $ownerSaveRoot
if ($ownerBefore -ne $ownerAfter) { throw 'Production save fingerprint changed during the audit; inspect without restoring or overwriting it.' }
Set-Content -LiteralPath (Join-Path $evidenceRoot 'owner-save-fingerprint.txt') -Value ('UNCHANGED ' + $ownerAfter) -Encoding UTF8
$log = [IO.File]::ReadAllText($logPath)
if ($exitCode -ne 0 -or $log -match 'error CS\d+|AUDIT FAIL|REGRESSION FAIL' -or !$log.Contains($marker)) {
    throw "Combat audit failed: $Phase exit=$exitCode. See $logPath"
}
Select-String -LiteralPath $logPath -SimpleMatch $marker | ForEach-Object { $_.Line }
