[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$OutputRoot)
$ErrorActionPreference = 'Stop'
$work = 'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011'
$production = Join-Path $OutputRoot 'Production'
New-Item -ItemType Directory -Path $production -Force | Out-Null
$files = @(
    @('scripts\uniform_sprites_v2.ps1', 'uniform_sprites_v2.ps1'),
    @('scripts\build_uniform_plan_v2.py', 'build_uniform_plan_v2.py'),
    @('scripts\uniform_plan_v2_1024x2048.json', 'uniform_plan_v2_1024x2048.json'),
    @('scripts\uniform_scale_summary_v2_1024x2048.json', 'uniform_scale_summary_v2_1024x2048.json'),
    @('qa_original_uniform_v2\manual_face_landmarks.json', 'original_face_landmarks.json'),
    @('inspection\source_sheet_crop_recommendations.json', 'source_sheet_crop_recommendations.json'),
    @('source_manifest.json', 'original_archive_file_mapping.json')
)
foreach ($file in $files) { Copy-Item -LiteralPath (Join-Path $work $file[0]) -Destination (Join-Path $production $file[1]) }
$readme = @'
NPC 비율 수정본 v2 — 1024×2048

수정 기준
1. 확정 원본 이미지에서 다시 제작했습니다.
2. 머리, 얼굴, 목, 몸통, 팔, 다리, 의상, 소품 전체에 하나의 동일 배율을 적용했습니다.
   가로/세로 배율이 같으며 머리와 신체 사이의 원래 비율을 유지합니다.
3. 기본 표정의 얼굴 폭을 수작업으로 측정한 기준에서 여성 약124px, 남성 약133.92px로 정리했습니다.
   남성 얼굴 폭의 기준은 여성 대비 약8%이며, 몸도 그 배율에 따라 함께 커집니다.
   얼굴 기울기, 머리카락, 수염, 표정 차이가 있어 육안상 크기는 약간 다를 수 있습니다.
4. 같은 캐릭터의 모든 표정과 변형에는 같은 전체 배율을 적용했습니다.
5. 그림을 다시 생성하거나 얼굴/몸을 부분적으로 변형하지 않았습니다.

납품 구성
- 모든 게임용 이미지: 1024×2048, 투명 RGBA PNG.
- 13명 × 기본6표정 =78장, Rhoda 악기 변형6장 추가, 총84장.
- 캐릭터별 폴더 안에 번호_표정 파일명으로 정리했습니다.
- Rhoda/Instrument 안에는 악기를 든6표정을 별도로 넣었습니다.
- Phoebe06은 원본의 편안한 표정을 유지하여 Content로 표기했습니다.
- Previews: 전체 기본 표정과 캐릭터별6표정 확인용 JPG.
- uniform_geometry_manifest.json: 원본 셀 범위, 배율, 위치, 캔버스 및 비율 보존 검증 기록.
- Production: 원본 파일 대응표, 측정 기준, 변환 계획 및 재현용 스크립트.

배치와 원본 특성
- 캐릭터 전체를 캔버스 안에 넣고 발 기준선은 위에서1968px에 맞췄습니다.
- 모든 캐릭터를 같은 키로 만들지는 않았습니다. 원래의 등신과 자세 차이를 유지합니다.
- Martha와 Rhoda는 원본부터 머리 대비 몸이 짧아, 얼굴 크기를 맞추면 다른 캐릭터보다 키가 작게 보입니다.
- 원본 시트는 표정별로 분리했으며 Rhoda의 부츠/악기 가장자리가 잘리지 않도록 셀 경계를 조정했습니다.
- 원본에 없는 세부 묘사를 추가하지 않고 투명도를 포함한 전체 이미지에 같은 배율을 적용했습니다.

최초512×1024 결과와 별도의 수정본입니다. 원본 ZIP은 변경하지 않았습니다.
'@
[System.IO.File]::WriteAllText((Join-Path $OutputRoot 'README_KO.txt'), $readme, [System.Text.UTF8Encoding]::new($false))
Write-Output "Documentation and reproducible scale plan copied to $OutputRoot"
