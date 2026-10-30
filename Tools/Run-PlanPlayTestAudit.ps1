param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe',
    [string]$IsolatedProject = '',
    [string]$EvidenceDirectory = '',
    [string]$LifeMigrationFixturePath = '',
    [string]$LifeActivityHistoryFixturePath = '',
    [switch]$IncludeGrowthAudit,
    [switch]$IncludeSettlementAudit,
    [switch]$IncludeProgressionAudit,
    [switch]$IncludeLifeCoreAudit,
    [switch]$IncludePersistenceAudit,
    [switch]$IncludeResourceAudit,
    [switch]$IncludeScheduleAudit,
    [switch]$IncludePresentationAudit,
    [switch]$PersistencePlayOnly
)

$ErrorActionPreference = 'Stop'
if ($PersistencePlayOnly) { $IncludePersistenceAudit = $true }
if ($IncludePresentationAudit) { $IncludeScheduleAudit = $true }
if ($IncludeScheduleAudit) { $IncludeResourceAudit = $true }
if ($IncludeResourceAudit) { $IncludePersistenceAudit = $true }
if ($IncludePersistenceAudit) { $IncludeLifeCoreAudit = $true }
if ($IncludeLifeCoreAudit) { $IncludeProgressionAudit = $true }
$repoRoot = [System.IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
if (!(Test-Path -LiteralPath $UnityEditor -PathType Leaf)) { throw 'Unity Editor is missing.' }
if (!$EvidenceDirectory) {
    $EvidenceDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ('UDT3-PlanPlay-' + [guid]::NewGuid().ToString('N'))
}
$evidenceRoot = [System.IO.Path]::GetFullPath($EvidenceDirectory)
foreach ($name in @('foundation', 'plan-play', 'calendar-play', 'life-resume', 'life-schedule', 'life-presentation')) {
    if (Test-Path -LiteralPath (Join-Path $evidenceRoot ($name + '.log'))) {
        throw 'Use a new evidence directory; prior audit logs must be preserved.'
    }
}
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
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
        throw 'Reuse requires an existing isolated audit project.'
    }
} elseif (Test-Path -LiteralPath $auditProject) {
    throw 'Fresh audit destination already exists.'
}
New-Item -ItemType Directory -Path $auditProject -Force | Out-Null
foreach ($folder in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditProject -Recurse -Force
}
$settings = [System.IO.File]::ReadAllText($settingsPath)
if ([regex]::Matches($settings, '(?m)^  companyName:').Count -ne 1 -or
    [regex]::Matches($settings, '(?m)^  productName:').Count -ne 1) { throw 'Cannot isolate PlayerSettings.' }
$settings = [regex]::Replace($settings, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settings = [regex]::Replace($settings, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[System.IO.File]::WriteAllText($settingsPath, $settings, [System.Text.UTF8Encoding]::new($false))

function Invoke-PlanAudit {
    param([string]$Name, [string]$Method, [string[]]$PassMarkers, [bool]$Rendered)
    $logPath = Join-Path $evidenceRoot ($Name + '.log')
    $unityArguments = @('-batchmode', '-projectPath', ('"' + $auditProject + '"'),
        '-executeMethod', $Method, '-logFile', ('"' + $logPath + '"'))
    if ($Name -eq 'foundation' -and $IncludePresentationAudit -and $LifeMigrationFixturePath) {
        if (!(Test-Path -LiteralPath $LifeMigrationFixturePath -PathType Leaf)) { throw 'Migration fixture is missing.' }
        $unityArguments += @('-lifeMigrationFixturePath', ('"' + [IO.Path]::GetFullPath($LifeMigrationFixturePath) + '"'))
    }
    if ($Name -eq 'foundation' -and $IncludePresentationAudit -and $LifeActivityHistoryFixturePath) {
        if (!(Test-Path -LiteralPath $LifeActivityHistoryFixturePath -PathType Leaf)) { throw 'Activity history migration fixture is missing.' }
        $unityArguments += @('-lifeActivityHistoryFixturePath', ('"' + [IO.Path]::GetFullPath($LifeActivityHistoryFixturePath) + '"'))
    }
    if ($Name -ne 'life-resume' -and $Name -ne 'life-schedule' -and $Name -ne 'life-presentation') { $unityArguments += '-udtLifeMemoryAudit' }
    if ($Name -eq 'life-resume') { $unityArguments += '-udtLifeManualCoreAudit' }
    if ($Name -eq 'life-resume' -and $IncludeResourceAudit) {
        $unityArguments += @('-lifeScreenshotDirectory', ('"' + (Join-Path $evidenceRoot 'life-screenshots') + '"'))
    }
    if ($Name -eq 'life-schedule') {
        $unityArguments += @('-lifeScheduleScreenshotDirectory', ('"' + (Join-Path $evidenceRoot 'schedule-screenshots') + '"'))
    }
    if ($Name -eq 'life-presentation') {
        $unityArguments += @('-lifePresentationScreenshotDirectory', ('"' + (Join-Path $evidenceRoot 'presentation-screenshots') + '"'))
    }
    if (!$Rendered) { $unityArguments += @('-nographics', '-quit') }
    elseif ($Name -eq 'plan-play') {
        $unityArguments += @('-planScreenshotDirectory', ('"' + (Join-Path $evidenceRoot 'plan-screenshots') + '"'))
    } else {
        $unityArguments += @('-calendarScreenshotPath', ('"' + (Join-Path $evidenceRoot 'calendar-play.png') + '"'))
    }
    $auditProcess = Start-Process -FilePath $UnityEditor -ArgumentList $unityArguments -WindowStyle Hidden -PassThru
    if (!$auditProcess.WaitForExit(900000)) {
        Stop-Process -Id $auditProcess.Id -ErrorAction SilentlyContinue
        throw "Audit timeout: $Name. Read $logPath"
    }
    $auditProcess.Refresh()
    $exitCode = $auditProcess.ExitCode
    Set-Content -LiteralPath (Join-Path $evidenceRoot ($Name + '-exit-code.txt')) -Value $exitCode -Encoding UTF8
    if (!(Test-Path -LiteralPath $logPath)) { throw "Missing log: $Name" }
    $auditLog = [System.IO.File]::ReadAllText($logPath)
    if ($exitCode -ne 0 -or $auditLog -match 'error CS\d+|AUDIT FAIL|REGRESSION FAIL') {
        throw "Audit failed: $Name, exit=$exitCode. Read $logPath"
    }
    foreach ($marker in $PassMarkers) {
        if (!$auditLog.Contains($marker)) { throw "Missing marker: $marker. Read $logPath" }
        Select-String -LiteralPath $logPath -SimpleMatch $marker | ForEach-Object { $_.Line }
    }
    if ($Name -eq 'calendar-play' -and
        ($auditLog -notmatch 'FirstOnGUI:True' -or $auditLog -notmatch 'SecondOnGUI:True' -or
         $auditLog -notmatch 'Screenshot:CAPTURED')) {
        throw "Calendar rendered verification incomplete. Read $logPath"
    }
    if (($IncludeGrowthAudit -or $IncludeSettlementAudit -or $IncludeProgressionAudit) -and $Name -eq 'plan-play' -and !$auditLog.Contains('GrowthPreview:PASS')) {
        throw "Growth rendered verification incomplete. Read $logPath"
    }
    if (($IncludeSettlementAudit -or $IncludeProgressionAudit) -and $Name -eq 'plan-play' -and !$auditLog.Contains('XpSettlement:PASS')) {
        throw "XP settlement rendered verification incomplete. Read $logPath"
    }
    if ($IncludeProgressionAudit -and $Name -eq 'plan-play' -and !$auditLog.Contains('CalendarProgression:PASS')) {
        throw "Plan calendar progression verification incomplete. Read $logPath"
    }
    if ($IncludeLifeCoreAudit -and $Name -eq 'plan-play' -and !$auditLog.Contains('LifeCoreVisit:PASS')) {
        throw "Life/Core rendered verification incomplete. Read $logPath"
    }
    if ($Name -eq 'plan-play' -and !$auditLog.Contains('Navigation:PASS')) {
        throw "Plan calendar, category, and popup navigation verification incomplete. Read $logPath"
    }
    if ($Name -eq 'plan-play' -and (!$auditLog.Contains('CompactLayout:PASS') -or !$auditLog.Contains('GaugeAnimation:PASS'))) {
        throw "Plan viewport layout or growth animation verification incomplete. Read $logPath"
    }
    if ($Name -eq 'plan-play' -and !$auditLog.Contains('SequentialActivity:PASS')) {
        throw "Sequential activity review verification incomplete. Read $logPath"
    }
}

Write-Output "Isolated Plan Play audit evidence: $evidenceRoot"
$foundationMethod = 'UDT3.EditorTools.ActivityPlanCatalogAudit.ExecuteWithRegression'
$foundationMarkers = @(
    'ACTIVITY PLAN CATALOG AUDIT PASS', 'PLAN FOUNDATION AUDIT PASS', 'LIFE CALENDAR AUDIT PASS',
    'C02-03 RESPONSIBILITY AUDIT PASS', 'PLAN PLAY FOUNDATION AUDIT PASS')
if ($IncludeGrowthAudit -or $IncludeSettlementAudit -or $IncludeProgressionAudit) {
    $foundationMethod = 'UDT3.EditorTools.StatGrowthAudit.ExecuteWithRegression'
    $foundationMarkers += @('STAT GROWTH AUDIT PASS', 'GROWTH PREVIEW FOUNDATION AUDIT PASS')
}
if ($IncludeSettlementAudit -or $IncludeProgressionAudit) {
    $foundationMethod = 'UDT3.EditorTools.PlanXpSettlementAudit.ExecuteWithRegression'
    $foundationMarkers += @('PLAN XP SETTLEMENT AUDIT PASS', 'XP SETTLEMENT FOUNDATION AUDIT PASS')
}
if ($IncludeProgressionAudit) {
    $foundationMethod = 'UDT3.EditorTools.HalfMonthXpProgressionAudit.ExecuteWithRegression'
    $foundationMarkers += @('HALF MONTH XP PROGRESSION AUDIT PASS', 'PLAN CALENDAR FOUNDATION AUDIT PASS')
}
if ($IncludeLifeCoreAudit) {
    $foundationMethod = 'UDT3.EditorTools.LifeCoreVisitAudit.ExecuteWithRegression'
    $foundationMarkers += @('LIFE CORE VISIT AUDIT PASS', 'LIFE CORE FOUNDATION AUDIT PASS')
}
if ($IncludePersistenceAudit) {
    $foundationMethod = 'UDT3.EditorTools.LifePersistenceAudit.ExecuteWithRegression'
    $foundationMarkers += @('LIFE PERSISTENCE AUDIT PASS', 'LIFE PERSISTENCE FOUNDATION AUDIT PASS')
}
if ($IncludeResourceAudit) {
    $foundationMethod = 'UDT3.EditorTools.LifeResourceAudit.ExecuteWithRegression'
    $foundationMarkers += @('LIFE RESOURCE AUDIT PASS', 'LIFE RESOURCE FOUNDATION AUDIT PASS')
}
if ($IncludeScheduleAudit) {
    $foundationMethod = 'UDT3.EditorTools.LifeCoreScheduleAudit.ExecuteWithRegression'
    $foundationMarkers += @('LIFE CORE SCHEDULE AUDIT PASS', 'LIFE CORE SCHEDULE FOUNDATION AUDIT PASS')
}
if ($IncludePresentationAudit) {
    $foundationMethod = 'UDT3.EditorTools.LifePresentationPlayModeAudit.ExecuteFoundationWithRegression'
    $foundationMarkers += @('TYPOGRAPHY AUDIT PASS', 'FATIGUE POLICY AUDIT PASS', 'ACTIVITY HISTORY AUDIT PASS',
        'ACTIVITY RESULT AUDIT PASS', 'LIFE PRESENTATION FOUNDATION AUDIT PASS')
}
if (!$PersistencePlayOnly) {
    Invoke-PlanAudit 'foundation' $foundationMethod $foundationMarkers $false
    Invoke-PlanAudit 'plan-play' 'UDT3.EditorTools.HalfMonthPlanPlayModeAudit.Execute' @('HALF MONTH PLAN PLAY MODE AUDIT PASS') $true
    Invoke-PlanAudit 'calendar-play' 'UDT3.EditorTools.LifeCalendarPlayModeAudit.Execute' @('LIFE CALENDAR PLAY MODE AUDIT PASS') $true
}
if ($IncludePersistenceAudit) {
    Invoke-PlanAudit 'life-resume' 'UDT3.EditorTools.LifePersistencePlayModeAudit.Execute' @('LIFE PERSISTENCE PLAY AUDIT PASS') $true
}
if ($IncludeScheduleAudit -and !$PersistencePlayOnly) {
    Invoke-PlanAudit 'life-schedule' 'UDT3.EditorTools.LifeCoreSchedulePlayModeAudit.Execute' @('LIFE CORE SCHEDULE PLAY AUDIT PASS') $true
}
if ($IncludePresentationAudit -and !$PersistencePlayOnly) {
    Invoke-PlanAudit 'life-presentation' 'UDT3.EditorTools.LifePresentationPlayModeAudit.Execute' @('LIFE PRESENTATION PLAY AUDIT PASS') $true
}
if ($PersistencePlayOnly) {
    Write-Output "Focused persistence Play check passed. Evidence: $evidenceRoot."
} else {
    Write-Output "Plan Play and regression checks passed. Inspect captured PNGs in $evidenceRoot."
}
