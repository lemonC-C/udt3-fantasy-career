param(
    [string]$UnityEditor='D:/unity/6000.6.0f1/Editor/Unity.exe',
    [string]$IsolatedProject='D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project',
    [Parameter(Mandatory=$true)][string]$EvidenceDirectory
)
$ErrorActionPreference='Stop'
$repoRoot=[IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot)).TrimEnd('\','/')
$auditRoot=[IO.Path]::GetFullPath($IsolatedProject).TrimEnd('\','/')
if($auditRoot.Equals($repoRoot,[StringComparison]::OrdinalIgnoreCase) -or $auditRoot.StartsWith($repoRoot+'\',[StringComparison]::OrdinalIgnoreCase) -or $repoRoot.StartsWith($auditRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Use an isolated project.'}
$settingsPath=Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$prior=[IO.File]::ReadAllText($settingsPath)
if($prior -notmatch '(?m)^  companyName: UDT3_AutomatedAudit\r?$' -or $prior -notmatch '(?m)^  productName: C02ResponsibilityConfirm\r?$'){throw 'Unknown isolated project.'}
if(Test-Path -LiteralPath (Join-Path $auditRoot 'Temp/UnityLockfile')){throw 'Audit project is open or locked.'}
$evidenceRoot=[IO.Path]::GetFullPath($EvidenceDirectory)
$logPath=Join-Path $evidenceRoot 'manuscript-play.log'
if(Test-Path -LiteralPath $logPath){throw 'Preserve existing evidence; choose a fresh directory.'}
New-Item -ItemType Directory -Path $evidenceRoot -Force | Out-Null
foreach($folder in @('Assets','Packages','ProjectSettings')){Copy-Item -LiteralPath (Join-Path $repoRoot $folder) -Destination $auditRoot -Recurse -Force}
$settings=[IO.File]::ReadAllText($settingsPath)
$settings=[regex]::Replace($settings,'(?m)^  companyName:[^\r\n]*','  companyName: UDT3_AutomatedAudit')
$settings=[regex]::Replace($settings,'(?m)^  productName:[^\r\n]*','  productName: C02ResponsibilityConfirm')
[IO.File]::WriteAllText($settingsPath,$settings,[Text.UTF8Encoding]::new($false))
$argsList=@('-batchmode','-projectPath',('"'+$auditRoot+'"'),'-executeMethod','UDT3.EditorTools.NpcManuscriptReviewAudit.Execute','-logFile',('"'+$logPath+'"'),'-npcManuscriptScreenshots',('"'+(Join-Path $evidenceRoot 'screenshots')+'"'))
$auditProcess=Start-Process -FilePath $UnityEditor -ArgumentList $argsList -WindowStyle Hidden -PassThru
if(!$auditProcess.WaitForExit(900000)){Stop-Process -Id $auditProcess.Id;throw 'Manuscript audit timed out.'}
$auditProcess.Refresh();$exitCode=$auditProcess.ExitCode
Set-Content -LiteralPath (Join-Path $evidenceRoot 'exit-code.txt') -Value $exitCode -Encoding UTF8
$log=[IO.File]::ReadAllText($logPath)
if($exitCode -ne 0 -or $log -match 'error CS\d+|AUDIT FAIL' -or !$log.Contains('NPC MANUSCRIPT PLAY AUDIT PASS')){throw "Manuscript audit failed: $exitCode. $logPath"}
Select-String -LiteralPath $logPath -SimpleMatch 'NPC MANUSCRIPT PLAY AUDIT PASS' | ForEach-Object {$_.Line}
