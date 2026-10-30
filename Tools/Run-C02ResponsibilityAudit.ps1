param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe'
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) {
    throw "Unity Editor not found: $UnityEditor"
}

# A separate project AND product identity isolate checkpoints from the open game.
$auditRoot = Join-Path ([System.IO.Path]::GetTempPath()) ('UDT3-C02-03-' + [guid]::NewGuid().ToString('N'))
$auditProject = Join-Path $auditRoot 'Project'
New-Item -ItemType Directory -Path $auditProject | Out-Null
foreach ($folder in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $projectRoot $folder) -Destination $auditProject -Recurse
}

$settingsPath = Join-Path $auditProject 'ProjectSettings/ProjectSettings.asset'
$settingsText = [System.IO.File]::ReadAllText($settingsPath)
if ([regex]::Matches($settingsText, '(?m)^  companyName:').Count -ne 1 -or
    [regex]::Matches($settingsText, '(?m)^  productName:').Count -ne 1) {
    throw 'Cannot safely isolate the copied PlayerSettings.'
}
$settingsText = [regex]::Replace($settingsText, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settingsText = [regex]::Replace($settingsText, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[System.IO.File]::WriteAllText($settingsPath, $settingsText, [System.Text.UTF8Encoding]::new($false))

$logPath = Join-Path $auditRoot 'C02-03-audit.log'
Write-Output "Isolated project: $auditProject"
Write-Output "Audit log: $logPath"
$unityArguments = @(
    '-batchmode', '-nographics', '-quit',
    '-projectPath', ('"' + $auditProject + '"'),
    '-executeMethod', 'UDT3.EditorTools.C02ResponsibilityConfirmAudit.Execute',
    '-logFile', ('"' + $logPath + '"')
)
$auditProcess = Start-Process -FilePath $UnityEditor -ArgumentList $unityArguments -WindowStyle Hidden -PassThru -Wait
if (!(Test-Path -LiteralPath $logPath)) {
    throw "Unity did not produce an audit log. Exit code: $($auditProcess.ExitCode)"
}
$auditLog = [System.IO.File]::ReadAllText($logPath)
if ($auditProcess.ExitCode -ne 0 -or !$auditLog.Contains('C02-03 RESPONSIBILITY AUDIT PASS')) {
    throw "C02-03 audit failed. Exit code: $($auditProcess.ExitCode). Read $logPath"
}
Select-String -LiteralPath $logPath -SimpleMatch 'C02-03 RESPONSIBILITY AUDIT PASS' |
    ForEach-Object { $_.Line }
Write-Output 'The copied project and log are retained for review. The source project and its saves were not used by the audit.'
