$ErrorActionPreference = 'Stop'
$taskRoot = 'D:\unity\project\UDT3\UDT3\Tools\ExplorationXpContract_20261031'
$taskClone = 'D:\Temp\UDT3TrustQuestAudit_20261020'
$taskReview = 'D:\unity\project\UDT3\Review\exploration_xp_contract_20261031'
$taskEditor = 'D:\unity\6000.6.0f1\Editor\Unity.exe'
$taskSettings = Get-Content -LiteralPath (Join-Path $taskClone 'ProjectSettings\ProjectSettings.asset') -Raw
if ($taskSettings -notmatch 'companyName: UDT3_AutomatedAudit' -or $taskSettings -notmatch 'productName: C02ResponsibilityConfirm') { throw 'Owned audit clone settings differ.' }
foreach ($taskName in @('ExplorationCurrentAudit.cs','ExplorationCurrentAudit.PolicyProbes.cs')) {
    Copy-Item -LiteralPath (Join-Path $taskRoot $taskName) -Destination (Join-Path $taskClone "Assets\_UDT3\Scripts\Editor\$taskName")
    Copy-Item -LiteralPath (Join-Path $taskRoot $taskName) -Destination (Join-Path $taskRoot "Executed\$taskName")
}
$taskProcess = Start-Process -FilePath $taskEditor -ArgumentList @('-batchmode','-nographics','-projectPath',$taskClone,'-executeMethod','UDT3.EditorTools.ExplorationCurrentAudit.Execute','-logFile',(Join-Path $taskReview 'actual-api-probe.log')) -WindowStyle Hidden -PassThru
$taskProcess.Id | Set-Content -LiteralPath (Join-Path $taskReview 'actual-api-probe.pid')
Write-Output "Owned current-policy probe started: $($taskProcess.Id)"
