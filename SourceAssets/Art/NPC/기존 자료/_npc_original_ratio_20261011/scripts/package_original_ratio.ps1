[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$OutputRoot,
      [Parameter(Mandatory=$true)][string]$WorkRoot)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$outDir=[System.IO.Path]::GetFullPath($OutputRoot).TrimEnd([char[]]'\/')
$workDir=[System.IO.Path]::GetFullPath($WorkRoot).TrimEnd([char[]]'\/')
$metadataDir=Join-Path $outDir 'Metadata'
$validationPath=Join-Path $workDir 'qa\final_original_ratio_validation.json'
if (-not (Test-Path -LiteralPath $validationPath)) { throw 'Final independent verification is required before packaging.' }
$validation=Get-Content -LiteralPath $validationPath -Raw | ConvertFrom-Json
if ($validation.status -ne 'complete' -or $validation.passed -ne $true) { throw 'Final verification has not passed.' }
foreach ($pair in @(
  @('original_source_manifest.json','original_source_manifest.json'),
  @('original_sprite_input_plan.json','original_source_cells.json'),
  @('qa\source_proportion_landmarks.json','source_proportion_landmarks.json'),
  @('qa\target_ratio_landmarks.json','target_ratio_landmarks.json'),
  @('scripts\original_ratio_plan.json','original_ratio_plan.json'),
  @('qa\original_ratio_plan_summary.json','original_ratio_fit_summary.json'),
  @('qa\final_original_ratio_validation.json','validation_report.json')
)) {
  Copy-Item -LiteralPath (Join-Path $workDir $pair[0]) -Destination (Join-Path $metadataDir $pair[1])
}
$readme=@'
NPC 원본 그림체 / 확정 비율 적용본

원본: 처음 첨부한 NPC.zip. 원본 PNG 69개에서 표정 84개를 추출했습니다.
비율 기준: NPC_Normal_13_HandHairFixed.png에 나온 캐릭터별 머리 길이, 전체 키, 기본 표정의 체격.

작업 내용
- 원본 얼굴, 헤어, 의상, 손동작, 소품, 채색과 질감의 픽셀을 기하 변환하여 재배치했습니다.
- 머리는 가로·세로에 같은 배율을 적용하고, 얼굴 아래 구간에서 신체 배율로 부드럽게 연결했습니다.
- 캐릭터별 확정 머리/키 비율과 상대 키를 적용했습니다. 기본 표정의 가로 체격을 기준으로 맞추고 다른 표정의 팔 동작과 포즈 차이는 유지했습니다.
- 새 그림 생성, 얼굴 재작성, 손·헤어 재채색은 수행하지 않았습니다. 크기 조절에 따른 픽셀 보간은 포함됩니다.
- 원본 파일과 이전 결과물은 보존했습니다.

파일 구성
- 모든 게임용 PNG: 1024×2048, RGBA, 투명 배경.
- 발 기준선: y=1968. 캔버스 전체를 같은 크기로 사용할 때 캐릭터 간 상대 키가 유지됩니다.
- 캐릭터별 폴더: 기본 표정 6개씩, 13명, 총 78개.
- Rhoda/Instrument: 악기 버전 표정 6개. 합계 84개.
- Phoebe의 6번째 표정은 원본의 Content를 유지했습니다.
- Previews: 전체 기본 표정 및 캐릭터별 표정 비교표. 밝은 배경/어두운 배경 JPEG 30개.
- Metadata: 원본 해시, 시트 분할 정보, 비율 측정, 변환 수치와 검증 결과.

사용 시 참고
상대 크기를 확인할 때는 같은 캔버스 배율과 발 기준선을 사용해 주세요.
각 이미지를 서로 독립적으로 외곽에 맞춰 자동 확대하면 캐릭터 간 키 차이가 달라집니다.
기존 표정별 고개 방향과 포즈 차이는 유지했습니다.
'@
[System.IO.File]::WriteAllText((Join-Path $outDir 'README_KO.txt'),$readme,[System.Text.UTF8Encoding]::new($false))
$zipPath=$outDir+'.zip'
if (Test-Path -LiteralPath $zipPath) { throw 'Archive already exists; preserve it and choose a new version.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($outDir,$zipPath,[System.IO.Compression.CompressionLevel]::Optimal,$true)
Get-Item -LiteralPath $zipPath | Select-Object FullName,Length
