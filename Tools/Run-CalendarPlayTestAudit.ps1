param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe'
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) {
    throw "Unity Editor not found: $UnityEditor"
}

# Clone source assets/settings. Never open the live project or use its save identity.
$auditRoot = Join-Path ([System.IO.Path]::GetTempPath()) ('UDT3-Calendar-' + [guid]::NewGuid().ToString('N'))
$auditProject = Join-Path $auditRoot 'Project'
New-Item -ItemType Directory -Path $auditProject | Out-Null
foreach ($folder in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $projectRoot $folder) -Destination $auditProject -Recurse
}
$settingsPath = Join-Path $auditProject 'ProjectSettings/ProjectSettings.asset'
$settingsText = [System.IO.File]::ReadAllText($settingsPath)
if ([regex]::Matches($settingsText, '(?m)^  companyName:').Count -ne 1 -or
    [regex]::Matches($settingsText, '(?m)^  productName:').Count -ne 1) {
    throw 'Cannot isolate the copied PlayerSettings.'
}
$settingsText = [regex]::Replace($settingsText, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settingsText = [regex]::Replace($settingsText, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[System.IO.File]::WriteAllText($settingsPath, $settingsText, [System.Text.UTF8Encoding]::new($false))

function Invoke-IsolatedAudit {
    param([string]$Name, [string]$Method, [string]$PassMarker, [bool]$PlayMode)
    $logPath = Join-Path $auditRoot ($Name + '.log')
    $unityArguments = @('-batchmode', '-projectPath', ('"' + $auditProject + '"'),
        '-executeMethod', $Method, '-logFile', ('"' + $logPath + '"'))
    if ($PlayMode) {
        # Render two Calendar sessions and a Bootstrap regression session, then exit.
        $unityArguments += @('-calendarScreenshotPath', ('"' + (Join-Path $auditRoot 'calendar-play.png') + '"'))
    } else {
        $unityArguments += @('-nographics', '-quit')
    }
    $auditProcess = Start-Process -FilePath $UnityEditor -ArgumentList $unityArguments -WindowStyle Hidden -PassThru
    if (!$auditProcess.WaitForExit(900000)) {
        Stop-Process -Id $auditProcess.Id -ErrorAction SilentlyContinue
        throw "Audit timed out: $Name. Read $logPath"
    }
    $auditProcess.Refresh()
    if (!(Test-Path -LiteralPath $logPath)) { throw "Audit log missing: $Name" }
    $auditLog = [System.IO.File]::ReadAllText($logPath)
    if ($auditProcess.ExitCode -ne 0 -or !$auditLog.Contains($PassMarker) -or
        $auditLog -match 'error CS\d+|AUDIT FAIL') {
        throw "Audit failed: $Name, exit=$($auditProcess.ExitCode). Read $logPath"
    }
    Select-String -LiteralPath $logPath -SimpleMatch $PassMarker | ForEach-Object { $_.Line }
}

Write-Output "Isolated project and evidence: $auditRoot"
Invoke-IsolatedAudit 'calendar' 'UDT3.EditorTools.LifeCalendarAudit.Execute' 'LIFE CALENDAR AUDIT PASS' $false
Invoke-IsolatedAudit 'core-regression' 'UDT3.EditorTools.C02ResponsibilityConfirmAudit.Execute' 'C02-03 RESPONSIBILITY AUDIT PASS' $false
Invoke-IsolatedAudit 'calendar-play' 'UDT3.EditorTools.LifeCalendarPlayModeAudit.Execute' 'LIFE CALENDAR PLAY MODE AUDIT PASS' $true
Write-Output "Verified. Review logs and calendar-play.png in $auditRoot"
