$ErrorActionPreference='Stop'
$sourceRoot='D:/unity/project/UDT3/UDT3'
$auditRoot='D:/CodexData/temp/UDT3-C05-20261007'
if(Test-Path -LiteralPath $auditRoot){throw 'Fresh isolated project required; prior evidence is never deleted.'}
New-Item -ItemType Directory -Path $auditRoot | Out-Null
foreach($folder in @('Assets','Packages','ProjectSettings')){Copy-Item -LiteralPath (Join-Path $sourceRoot $folder) -Destination (Join-Path $auditRoot $folder) -Recurse}
$settingsPath=Join-Path $auditRoot 'ProjectSettings/ProjectSettings.asset'
$settings=[IO.File]::ReadAllText($settingsPath)
$settings=[regex]::Replace($settings,'(?m)^  companyName:[^\r\n]*','  companyName: UDT3_C05_Audit')
$settings=[regex]::Replace($settings,'(?m)^  productName:[^\r\n]*','  productName: C05FullPack')
[IO.File]::WriteAllText($settingsPath,$settings,[Text.UTF8Encoding]::new($false))
foreach($folder in @('C05CanonAssembly_20261007','CoreC01Phase7_20261006','CoreC02Phase7_20261006')){
    New-Item -ItemType Directory -Path (Join-Path $auditRoot "Tools/$folder") -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $sourceRoot "Tools/$folder") -Destination (Join-Path $auditRoot 'Tools') -Recurse -Force
}
Copy-Item -LiteralPath (Join-Path $sourceRoot 'Tools/C05CanonAssembly_20261007/C05FullPackAudit.cs') -Destination (Join-Path $auditRoot 'Assets/_UDT3/Scripts/Editor/C05FullPackAudit.cs')
$argsList=@('-batchmode','-nographics','-quit','-projectPath',('"'+$auditRoot+'"'),'-executeMethod','UDT3.EditorTools.C05FullPackAudit.Execute','-logFile',('"'+$sourceRoot+'/Tools/C05CanonAssembly_20261007/unity-audit.log"'))
$auditProcess=Start-Process -FilePath 'D:/unity/6000.6.0f1/Editor/Unity.exe' -ArgumentList $argsList -WindowStyle Hidden -PassThru
Write-Output "Isolated C05 Unity audit process: $($auditProcess.Id)"
