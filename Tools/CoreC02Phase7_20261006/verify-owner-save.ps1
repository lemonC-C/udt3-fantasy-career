$ErrorActionPreference = 'Stop'
$taskRepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$taskSettings = [IO.File]::ReadAllText((Join-Path $taskRepoRoot 'ProjectSettings/ProjectSettings.asset'))
$taskCompany = [regex]::Match($taskSettings,'(?m)^  companyName: ([^\r\n]+)').Groups[1].Value.Trim('"')
$taskProduct = [regex]::Match($taskSettings,'(?m)^  productName: ([^\r\n]+)').Groups[1].Value.Trim('"')
$taskLocalLow = Join-Path (Split-Path -Parent ([Environment]::GetFolderPath('LocalApplicationData'))) 'LocalLow'
$taskOwnerPath = Join-Path (Join-Path $taskLocalLow $taskCompany) $taskProduct
$taskAuditPath = Join-Path $PSScriptRoot 'audit-01'
if (!(Test-Path -LiteralPath $taskAuditPath -PathType Container)) { throw 'Existing audit-01 evidence is required.' }
$taskFiles = @()
if (Test-Path -LiteralPath $taskOwnerPath -PathType Container) {
    $taskFiles = @(Get-ChildItem -LiteralPath $taskOwnerPath -Recurse -File | Where-Object {
        $_.Name -match '\.json(?:\.(?:bak|tmp))?$'
    } | Sort-Object FullName)
    $taskLines = @(foreach ($taskFile in $taskFiles) {
        $taskFile.FullName.Substring($taskOwnerPath.Length) + '|' + $taskFile.LastWriteTimeUtc.Ticks + '|' +
            (Get-FileHash -LiteralPath $taskFile.FullName -Algorithm SHA256).Hash
    })
    $taskSha = [Security.Cryptography.SHA256]::Create()
    try { $taskFingerprint = [Convert]::ToBase64String($taskSha.ComputeHash([Text.Encoding]::UTF8.GetBytes(($taskLines -join "`n")))) }
    finally { $taskSha.Dispose() }
} else { $taskFingerprint = 'ABSENT' }
$taskBefore = [IO.File]::ReadAllText((Join-Path $taskAuditPath 'owner-save-fingerprint-before.txt')).Trim()
$taskCurrent = [pscustomobject]@{
    status = $(if ($taskFingerprint -eq $taskBefore) { 'UNCHANGED' } else { 'CHANGED' })
    fileCount = $taskFiles.Count
    comparisonMethod = 'Exact original PowerShell Get-SaveFingerprint timestamp/order/encoding'
    ownerSaveReadOnly = $true
}
[IO.File]::WriteAllText((Join-Path $taskAuditPath 'owner-save-fingerprint-final.txt'), $taskFingerprint, [Text.UTF8Encoding]::new($false))
[IO.File]::WriteAllText((Join-Path $taskAuditPath 'owner-save-final-check.json'), ($taskCurrent | ConvertTo-Json), [Text.UTF8Encoding]::new($false))
$taskCurrent | ConvertTo-Json
if ($taskCurrent.status -ne 'UNCHANGED') { throw 'Owner save fingerprint changed; never restore or overwrite it.' }
