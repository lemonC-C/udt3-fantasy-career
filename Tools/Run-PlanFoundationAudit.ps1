param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe',
    [string]$IsolatedProject = '',
    [string]$EvidenceDirectory = ''
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) { throw 'Unity Editor is missing.' }
if (!$EvidenceDirectory) {
    $EvidenceDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ('UDT3-Plan-' + [guid]::NewGuid().ToString('N'))
}
$evidenceRoot = [System.IO.Path]::GetFullPath($EvidenceDirectory)
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
$logPath = Join-Path $evidenceRoot 'plan-foundation-regression.log'
if (Test-Path -LiteralPath $logPath) { throw 'Use a new evidence directory; an audit log already exists.' }

$reuse = ![string]::IsNullOrWhiteSpace($IsolatedProject)
if (!$reuse) { $IsolatedProject = Join-Path $evidenceRoot 'Project' }
$auditProject = [System.IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\', '/')
$sourcePath = $repoRoot.TrimEnd('\', '/')
if ($auditProject.Equals($sourcePath, [StringComparison]::OrdinalIgnoreCase) -or
    $auditProject.StartsWith($sourcePath + '\', [StringComparison]::OrdinalIgnoreCase) -or
    $sourcePath.StartsWith($auditProject + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Audit project and production paths must not overlap.'
}
if (Test-Path -LiteralPath (Join-Path $auditProject 'Temp/UnityLockfile')) {
    throw 'The isolated Unity project is already open.'
}
$settingsPath = Join-Path $auditProject 'ProjectSettings/ProjectSettings.asset'
if ($reuse) {
    $existing = [System.IO.File]::ReadAllText($settingsPath)
    if ($existing -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or
        $existing -notmatch '(?m)^  productName: C02ResponsibilityConfirm\r?$') {
        throw 'Reuse requires a previously isolated audit project.'
    }
} elseif (Test-Path -LiteralPath $auditProject) {
    throw 'A fresh audit destination must not exist.'
}
New-Item -ItemType Directory -Path $auditProject -Force | Out-Null
foreach ($folder in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditProject -Recurse -Force
}
$settingsText = [System.IO.File]::ReadAllText($settingsPath)
if ([regex]::Matches($settingsText, '(?m)^  companyName:').Count -ne 1 -or
    [regex]::Matches($settingsText, '(?m)^  productName:').Count -ne 1) {
    throw 'Cannot isolate the copied PlayerSettings.'
}
$settingsText = [regex]::Replace($settingsText, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settingsText = [regex]::Replace($settingsText, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[System.IO.File]::WriteAllText($settingsPath, $settingsText, [System.Text.UTF8Encoding]::new($false))

$unityArguments = @('-batchmode', '-nographics', '-quit', '-projectPath', ('"' + $auditProject + '"'),
    '-executeMethod', 'UDT3.EditorTools.HalfMonthPlanAudit.ExecuteWithRegression',
    '-logFile', ('"' + $logPath + '"'))
Write-Output "Audit evidence: $evidenceRoot"
$auditProcess = Start-Process -FilePath $UnityEditor -ArgumentList $unityArguments -WindowStyle Hidden -PassThru
if (!$auditProcess.WaitForExit(900000)) {
    Stop-Process -Id $auditProcess.Id -ErrorAction SilentlyContinue
    throw "Audit timeout. Read $logPath"
}
$auditProcess.Refresh()
$exitCode = $auditProcess.ExitCode
Set-Content -LiteralPath (Join-Path $evidenceRoot 'exit-code.txt') -Value $exitCode -Encoding UTF8
if (!(Test-Path -LiteralPath $logPath)) { throw 'Unity did not create the audit log.' }
$auditLog = [System.IO.File]::ReadAllText($logPath)
$markers = @('PLAN FOUNDATION AUDIT PASS', 'LIFE CALENDAR AUDIT PASS',
    'C02-03 RESPONSIBILITY AUDIT PASS', 'PLAN FOUNDATION REGRESSION PASS')
if ($exitCode -ne 0 -or $auditLog -match 'error CS\d+|AUDIT FAIL|REGRESSION FAIL') {
    throw "Unity audit failed, exit=$exitCode. Read $logPath"
}
foreach ($marker in $markers) {
    if (!$auditLog.Contains($marker)) { throw "Missing result: $marker. Read $logPath" }
    Select-String -LiteralPath $logPath -SimpleMatch $marker | ForEach-Object { $_.Line }
}
Write-Output "Plan foundation verified, Unity exit=$exitCode. This did not test a Plan Play screen."
