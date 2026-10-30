from pathlib import Path

repo = Path(__file__).resolve().parents[2]
old = (repo / 'Tools/Run-CoreC01Phase7Audit.ps1').read_text(encoding='utf-8-sig')
new = old.replace('C01 Phase7', 'C02 Phase7').replace('c01-phase7.log', 'c02-phase7.log')
new = new.replace("$candidateRoot = 'Tools/CoreC01Phase7_20261006'", """$candidateRoot = 'Tools/CoreC01Phase7_20261006'
$c02Root = 'Tools/CoreC02Phase7_20261006'
$c02Manifest = [IO.File]::ReadAllText((Join-Path $repoRoot \"$c02Root/candidate-manifest.json\")) | ConvertFrom-Json
$adoption = [IO.File]::ReadAllText((Join-Path $repoRoot \"$c02Root/adoption1.json\")) | ConvertFrom-Json
if ($adoption.status -ne 'OwnerApprovedCurrent' -or $adoption.exactIdCount -ne 1) {
    throw 'C02 exact one-ID Owner adoption must be present.'
}
$c02Files = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot $c02Root) -Recurse -File | Where-Object {
    $_.FullName -notmatch '[\\\\/]audit-[0-9]+[\\\\/]' -and $_.FullName -notmatch '[\\\\/]notion-(before|after|runtime-before|runtime-after)[\\\\/]'
} | ForEach-Object { $_.FullName.Substring($repoRoot.Length + 1).Replace('\\','/') })
$inputRelativePaths += $c02Files
foreach ($source in $c02Manifest.sources) {
    if (![IO.Path]::IsPathRooted($source.path)) { $inputRelativePaths += $source.path }
}""")
new = new.replace('foreach ($source in $candidateManifest.sources) {\n        $dependencyPath', 'foreach ($source in @($candidateManifest.sources) + @($c02Manifest.sources)) {\n        $dependencyPath')
new = new.replace('UDT3.EditorTools.C01Phase7Audit.Execute', 'UDT3.EditorTools.C02Phase7Audit.Execute')
new = new.replace("$markers = @('C01 PHASE7", "$markers = @('C02 PHASE7 CANDIDATE AUDIT PASS', 'C01 PHASE7")
new = new.replace("$summary = [pscustomobject]", """$c02ReportPath = Join-Path $evidenceRoot 'core-c02-phase7-report.json'
$c02Report = if (Test-Path -LiteralPath $c02ReportPath -PathType Leaf) {
    [IO.File]::ReadAllText($c02ReportPath) | ConvertFrom-Json
} else { $null }
$summary = [pscustomobject]""")
new = new.replace('candidateReport=$report;', 'candidateReport=$c02Report; c01RegressionReport=$report;')
new = new.replace('Latest C01 candidate and legacy regression are separate scopes.', 'Latest C02 and C01 candidates and legacy regression are separate scopes.')
new = new.replace('Latest C01 candidate and preserved legacy regression passed.', 'Latest C02/C01 candidates and preserved legacy regression passed.')
new = new.replace("if ($exitCode -ne 0 -or $compileErrors -ne 0 -or $log -match", "if ($null -eq $c02Report -or $null -eq $report -or $exitCode -ne 0 -or $compileErrors -ne 0 -or $log -match")
new = new.replace("$inputRelativePaths = @($inputRelativePaths | Sort-Object -Unique)", "$inputRelativePaths += 'Tools/Run-CoreC02Phase7Audit.ps1'\n$inputRelativePaths = @($inputRelativePaths | Sort-Object -Unique)")
target = repo / 'Tools/Run-CoreC02Phase7Audit.ps1'
target.write_text(new, encoding='utf-8-sig')
print(target)
