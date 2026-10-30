$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$conceptRoot='N:\개인\0게임개발\UDT3\Art\NPC\NPC_PastelLine_Concept_20261011'
$publishRoot='N:\개인\0게임개발\UDT3\Art\NPC\NPC_PastelLine_Normal13_1024x2048_20261011'
$names=@('Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro','Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna')
if (Test-Path -LiteralPath $publishRoot) { throw 'Preserve existing publish folder; choose a new version.' }
$inputs=@($names | ForEach-Object { Join-Path $conceptRoot ('NormalPNGs\'+$_+'\'+$_+'_01_Normal.png') })
foreach ($p in $inputs) { if (-not (Test-Path -LiteralPath $p)) { throw ('Export incomplete: '+$p) } }
$validationPath=Join-Path $conceptRoot 'NormalPNGs\Metadata\final_concept_export_validation.json'
$validation=Get-Content -LiteralPath $validationPath -Raw | ConvertFrom-Json
if ($validation.passed -ne $true) { throw 'Final concept export validation has not passed.' }
[System.IO.Directory]::CreateDirectory($publishRoot) | Out-Null
[System.IO.Directory]::CreateDirectory((Join-Path $publishRoot 'Concept')) | Out-Null
[System.IO.Directory]::CreateDirectory((Join-Path $publishRoot 'Metadata')) | Out-Null
foreach ($name in $names) {
  $charDir=Join-Path $publishRoot $name
  [System.IO.Directory]::CreateDirectory($charDir) | Out-Null
  Copy-Item -LiteralPath (Join-Path $conceptRoot ('NormalPNGs\'+$name+'\'+$name+'_01_Normal.png')) -Destination (Join-Path $charDir ($name+'_01_Normal.png'))
}
foreach ($leaf in @('NPC_Normal_13_PastelLine_Final.png','NPC_Normal_13_PastelLine_Final_White.jpg','NPC_Normal_13_PastelLine_Final_Dark.jpg')) {
  Copy-Item -LiteralPath (Join-Path $conceptRoot $leaf) -Destination (Join-Path $publishRoot ('Concept\'+$leaf))
}
foreach ($leaf in @('generation_prompt.txt','generation_prompt_style_correction.txt','reference_roles.json','visual_style_review.json')) {
  Copy-Item -LiteralPath (Join-Path $conceptRoot $leaf) -Destination (Join-Path $publishRoot ('Metadata\'+$leaf))
}
foreach ($dir in @('Metadata','Previews')) {
  $from=Join-Path $conceptRoot ('NormalPNGs\'+$dir)
  if (Test-Path -LiteralPath $from) {
    $to=Join-Path $publishRoot $dir
    [System.IO.Directory]::CreateDirectory($to) | Out-Null
    foreach ($f in Get-ChildItem -LiteralPath $from -File) { Copy-Item -LiteralPath $f.FullName -Destination (Join-Path $to $f.Name) }
  }
}
$readme=@'
NPC 새 화풍 / 기본 표정 13명 시안

첨부한 참고의 가는 갈색·먹색 선, 평면적인 파스텔 채색, 간결한 셀 명암을 적용하여 내장 image_gen 도구로 새로 생성했습니다.
기존 13명의 헤어 색, 피부색, 주요 의상·소품, 나이와 체격을 캐릭터 디자인 기준으로 사용했습니다.
전체 키를 약5% 늘리는 방향으로 요청했으며, 생성본의 실제 머리 대비 키 변화는 캐릭터에 따라 대략5–13%로 추정됩니다. 정밀한5% 좌표 변환 결과는 아닙니다.

파일
- 캐릭터별 폴더: 기본 표정(Normal) 1개씩, 총13개 PNG.
- 모든 개별 PNG는1024×2048 RGBA·투명 배경이며 발끝 기준선은y=1968입니다.
- Concept: 전체13명 시안 PNG(1536×1024) 및 흰색/어두운 배경 JPEG.
- Previews: 개별 PNG를 동일 축척으로 비교하는 이미지.
- Metadata: 생성 프롬프트, 참고 역할, 추출·배치 정보와 검증 기록.

개별1024×2048 PNG는 전체1536×1024 생성 시안에서 캐릭터를 분리한 뒤 공통 균일 배율로 확대·배치한 파일입니다. 캐릭터별로 독립 생성한 네이티브1024×2048 원본은 아닙니다.
이웃 캐릭터와 이름표만 제외하고, 새 생성본의 캐릭터 그림과 손·소품·신발을 추출했습니다. 분리 단계에서 신체 비율을 추가로 늘리거나 줄이지 않았습니다.
이번 패키지는 기본 표정13명의 새 화풍 시안입니다.
'@
[System.IO.File]::WriteAllText((Join-Path $publishRoot 'README_KO.txt'),$readme,[System.Text.UTF8Encoding]::new($false))
$zip=$publishRoot+'.zip'
if (Test-Path -LiteralPath $zip) { throw 'Archive already exists; preserve it.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($publishRoot,$zip,[System.IO.Compression.CompressionLevel]::Optimal,$true)
Get-Item -LiteralPath $zip | Select-Object FullName,Length
