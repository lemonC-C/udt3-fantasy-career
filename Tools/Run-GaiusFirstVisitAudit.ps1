param(
    [string]$UnityEditor = 'D:/unity/6000.6.0f1/Editor/Unity.exe',
    [string]$IsolatedProject = 'D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project',
    [Parameter(Mandatory=$true)][string]$EvidenceDirectory,
    [ValidateSet('foundation','regression','routine-play','life-resume','life-schedule','life-presentation','catalog','rehearsal-play','npc-foundation','npc-play','stage0-foundation','stage0-play','micro-foundation','micro-play','npc13-stage0-foundation','npc13-stage0-play','npc-auto-foundation','npc-auto-play','absence-play','work-foundation','work-play','stage1-foundation','stage1-play','stage1-entry-foundation','stage1-entry-play','stage1-memory-foundation','stage1-memory-play','stage1-micro-foundation','stage1-micro-play','life-completion-foundation','purchase-foundation','purchase-play','life-completion-composite')][string]$Phase = 'foundation'
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot)).TrimEnd('\','/')
$auditRoot = [IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\','/')
if ($auditRoot.Equals($repoRoot, [StringComparison]::OrdinalIgnoreCase) -or
    $auditRoot.StartsWith($repoRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or
    $repoRoot.StartsWith($auditRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Audit must use a separate project.' }
$settingsPath = Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$priorSettings = [IO.File]::ReadAllText($settingsPath)
if ($priorSettings -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or
    $priorSettings -notmatch '(?m)^  productName: C02ResponsibilityConfirm\r?$') { throw 'Only a known isolated audit project may be reused.' }
if (Test-Path -LiteralPath (Join-Path $auditRoot 'Temp/UnityLockfile')) { throw 'Isolated project is open or has an unresolved lock.' }
$evidenceRoot = [IO.Path]::GetFullPath($EvidenceDirectory)
$logPath = Join-Path $evidenceRoot ($Phase + '.log')
if (Test-Path -LiteralPath $logPath) { throw 'Use a new evidence directory. Preserve previous logs.' }
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
foreach ($folder in @('Assets','Packages','ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditRoot -Recurse -Force
}
$settings = [IO.File]::ReadAllText($settingsPath)
$settings = [regex]::Replace($settings, '(?m)^  companyName:[^\r\n]*', '  companyName: UDT3_AutomatedAudit')
$settings = [regex]::Replace($settings, '(?m)^  productName:[^\r\n]*', '  productName: C02ResponsibilityConfirm')
[IO.File]::WriteAllText($settingsPath, $settings, [Text.UTF8Encoding]::new($false))
$methods = @{
    'life-completion-composite' = 'UDT3.EditorTools.LifeCompletionCompositeAudit.Execute'
    'purchase-foundation' = 'UDT3.EditorTools.VisitPurchaseAudit.Execute'
    'purchase-play' = 'UDT3.EditorTools.VisitPurchasePlayAudit.Execute'
    'stage1-micro-foundation' = 'UDT3.EditorTools.Stage1MicroAudit.Execute'
    'stage1-micro-play' = 'UDT3.EditorTools.Stage1MicroPlayModeAudit.Execute'
    'life-completion-foundation' = 'UDT3.EditorTools.LifeCompletionAudit.Execute'
    'stage1-memory-foundation' = 'UDT3.EditorTools.Stage1MemoryAudit.Execute'
    'stage1-memory-play' = 'UDT3.EditorTools.Stage1MemoryPlayModeAudit.Execute'
    'stage1-entry-foundation' = 'UDT3.EditorTools.Stage1EntryAudit.Execute'
    'stage1-entry-play' = 'UDT3.EditorTools.Stage1EntryPlayModeAudit.Execute'
    'stage1-foundation' = 'UDT3.EditorTools.Stage1RoutineAudit.Execute'
    'stage1-play' = 'UDT3.EditorTools.Stage1RoutinePlayModeAudit.Execute'
    'work-foundation' = 'UDT3.EditorTools.VisitPreludeAudit.Execute'
    'work-play' = 'UDT3.EditorTools.VisitWorkPlayAudit.Execute'
    'absence-play' = 'UDT3.EditorTools.VisitAbsencePlayAudit.Execute'
    'npc-auto-foundation' = 'UDT3.EditorTools.NpcAutomaticAudit.Execute'
    'npc-auto-play' = 'UDT3.EditorTools.NpcAutomaticPlayModeAudit.Execute'
    'npc13-stage0-foundation' = 'UDT3.EditorTools.Npc13Stage0Audit.Execute'
    'npc13-stage0-play' = 'UDT3.EditorTools.Npc13Stage0PlayModeAudit.Execute'
    'micro-foundation' = 'UDT3.EditorTools.RoutineMicroAudit.Execute'
    'micro-play' = 'UDT3.EditorTools.RoutineMicroPlayModeAudit.Execute'
    'stage0-foundation' = 'UDT3.EditorTools.RoutineSituationAudit.Execute'
    'stage0-play' = 'UDT3.EditorTools.RoutineSituationPlayModeAudit.Execute'
    'npc-foundation' = 'UDT3.EditorTools.NpcFirstVisitAudit.Execute'
    'npc-play' = 'UDT3.EditorTools.NpcFirstVisitPlayModeAudit.Execute'
    'catalog' = 'UDT3.EditorTools.DialogueRehearsalAudit.Execute'
    'rehearsal-play' = 'UDT3.EditorTools.DialogueRehearsalPlayAudit.Execute'
    'foundation' = 'UDT3.EditorTools.RoutineDialogueAudit.Execute'
    'regression' = 'UDT3.EditorTools.LifePresentationPlayModeAudit.ExecuteFoundationWithRegression'
    'routine-play' = 'UDT3.EditorTools.RoutineDialoguePlayModeAudit.Execute'
    'life-resume' = 'UDT3.EditorTools.LifePersistencePlayModeAudit.Execute'
    'life-schedule' = 'UDT3.EditorTools.LifeCoreSchedulePlayModeAudit.Execute'
    'life-presentation' = 'UDT3.EditorTools.LifePresentationPlayModeAudit.Execute'
}
$markers = @{
    'life-completion-composite' = 'LIFE COMPLETION COMPOSITE AUDIT PASS'
    'purchase-foundation' = 'VISIT PURCHASE AUDIT PASS'
    'purchase-play' = 'VISIT PURCHASE PLAY AUDIT PASS'
    'stage1-micro-foundation' = 'STAGE1 MICRO AUDIT PASS'
    'stage1-micro-play' = 'STAGE1 MICRO PLAY AUDIT PASS'
    'life-completion-foundation' = 'LIFE COMPLETION AUDIT PASS'
    'stage1-memory-foundation' = 'STAGE1 MEMORY AUDIT PASS'
    'stage1-memory-play' = 'STAGE1 MEMORY PLAY AUDIT PASS'
    'stage1-entry-foundation' = 'STAGE1 ENTRY AUDIT PASS'
    'stage1-entry-play' = 'STAGE1 ENTRY PLAY AUDIT PASS'
    'stage1-foundation' = 'STAGE1 ROUTINE AUDIT PASS'
    'stage1-play' = 'STAGE1 ROUTINE PLAY AUDIT PASS'
    'work-foundation' = 'VISIT PRELUDE AUDIT PASS'
    'work-play' = 'VISIT WORK PLAY AUDIT PASS'
    'absence-play' = 'VISIT ABSENCE PLAY AUDIT PASS'
    'npc-auto-foundation' = 'NPC AUTOMATIC AUDIT PASS'
    'npc-auto-play' = 'NPC AUTOMATIC PLAY AUDIT PASS'
    'npc13-stage0-foundation' = 'NPC13 STAGE0 AUDIT PASS'
    'npc13-stage0-play' = 'NPC13 STAGE0 PLAY AUDIT PASS'
    'micro-foundation' = 'ROUTINE MICRO AUDIT PASS'
    'micro-play' = 'ROUTINE MICRO PLAY AUDIT PASS'
    'stage0-foundation' = 'ROUTINE SITUATION AUDIT PASS'
    'stage0-play' = 'ROUTINE SITUATION PLAY AUDIT PASS'
    'npc-foundation' = 'NPC FIRST VISIT AUDIT PASS'
    'npc-play' = 'NPC FIRST VISIT PLAY AUDIT PASS'
    'catalog' = 'GAIUS CATALOG AUDIT PASS'
    'rehearsal-play' = 'GAIUS REHEARSAL PLAY AUDIT PASS'
    'foundation' = 'ROUTINE DIALOGUE AUDIT PASS'
    'regression' = 'LIFE PRESENTATION FOUNDATION AUDIT PASS'
    'routine-play' = 'ROUTINE DIALOGUE PLAY AUDIT PASS'
    'life-resume' = 'LIFE PERSISTENCE PLAY AUDIT PASS'
    'life-schedule' = 'LIFE CORE SCHEDULE PLAY AUDIT PASS'
    'life-presentation' = 'LIFE PRESENTATION PLAY AUDIT PASS'
}
$argsList = @('-batchmode','-projectPath',('"'+$auditRoot+'"'),'-executeMethod',$methods[$Phase],'-logFile',('"'+$logPath+'"'))
if ($Phase -in @('foundation','regression','catalog','npc-foundation','stage0-foundation','micro-foundation','npc13-stage0-foundation','npc-auto-foundation','work-foundation','stage1-foundation','stage1-entry-foundation','stage1-memory-foundation','stage1-micro-foundation','life-completion-foundation','purchase-foundation','life-completion-composite')) { $argsList += @('-nographics','-quit','-udtLifeMemoryAudit') }
if ($Phase -eq 'npc13-stage0-foundation') { $argsList += @('-npc13Evidence',('"'+(Join-Path $evidenceRoot 'routes')+'"')) }
if ($Phase -eq 'npc-foundation') { $argsList += @('-npcFirstVisitEvidence',('"'+$evidenceRoot+'"')) }
if ($Phase -eq 'life-completion-composite') { $argsList += @('-npcFirstVisitEvidence',('"'+(Join-Path $evidenceRoot 'first-visits')+'"')) }
if ($Phase -in @('stage0-play','micro-play','npc13-stage0-play','npc-auto-play','absence-play','work-play','stage1-play','stage1-entry-play','stage1-memory-play','stage1-micro-play','purchase-play')) { $argsList += @('-stage0Screenshots',('"'+(Join-Path $evidenceRoot 'screenshots')+'"')) }
if ($Phase -eq 'npc-play') { $argsList += @('-npcFirstVisitScreenshots',('"'+(Join-Path $evidenceRoot 'npc-screenshots')+'"')) }
if ($Phase -eq 'catalog') { $argsList += @('-gaiusSourceRoot',('"'+(Join-Path $repoRoot 'Tools/GaiusApprovedSources')+'"')) }
if ($Phase -eq 'rehearsal-play') { $argsList += @('-gaiusScreenshots',('"'+(Join-Path $evidenceRoot 'rehearsal-screenshots')+'"')) }
if ($Phase -eq 'routine-play') { $argsList += @('-routineDialogueScreenshotDirectory',('"'+(Join-Path $evidenceRoot 'routine-screenshots')+'"')) }
if ($Phase -eq 'life-resume') { $argsList += @('-udtLifeManualCoreAudit','-lifeScreenshotDirectory',('"'+(Join-Path $evidenceRoot 'resume-screenshots')+'"')) }
if ($Phase -eq 'life-schedule') { $argsList += @('-lifeScheduleScreenshotDirectory',('"'+(Join-Path $evidenceRoot 'schedule-screenshots')+'"')) }
if ($Phase -eq 'life-presentation') { $argsList += @('-lifePresentationScreenshotDirectory',('"'+(Join-Path $evidenceRoot 'presentation-screenshots')+'"')) }
$taskProcess = Start-Process -FilePath $UnityEditor -ArgumentList $argsList -WindowStyle Hidden -PassThru
$timeoutMs = if ($Phase -eq 'npc13-stage0-play') { 1800000 } else { 900000 }
if (!$taskProcess.WaitForExit($timeoutMs)) {
    Stop-Process -Id $taskProcess.Id
    throw "Audit timed out: $Phase"
}
$taskProcess.Refresh()
$exitCode = $taskProcess.ExitCode
Set-Content -LiteralPath (Join-Path $evidenceRoot ($Phase+'-exit-code.txt')) -Value $exitCode -Encoding UTF8
$log = [IO.File]::ReadAllText($logPath)
if ($exitCode -ne 0 -or $log -match 'error CS\d+|AUDIT FAIL|REGRESSION FAIL' -or !$log.Contains($markers[$Phase])) {
    throw "Audit failed: $Phase exit=$exitCode. See $logPath"
}
Select-String -LiteralPath $logPath -SimpleMatch $markers[$Phase] | ForEach-Object { $_.Line }
