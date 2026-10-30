[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$OutputRoot)
$ErrorActionPreference='Stop'
$work='N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011'
$production=Join-Path $OutputRoot 'Production'
New-Item -ItemType Directory -Path $production -Force | Out-Null
$files=@(
    @('scripts\reference_sprites_v3.ps1','reference_sprites_v3.ps1'),
    @('scripts\build_reference_plan_v3.py','build_reference_plan_v3.py'),
    @('scripts\reference_plan_v3_1024x2048.json','reference_plan_v3_1024x2048.json'),
    @('scripts\preview_uniform_v2.ps1','preview_1024x2048.ps1'),
    @('qa_reference_v3\reference_size_summary_v3.json','reference_size_summary_v3.json'),
    @('qa_reference_v3\reference_registration.json','reference_registration.json'),
    @('qa_reference_v3\reference_registration_notes.txt','reference_registration_notes.txt'),
    @('qa_reference_v3\target_bbox_measurements.json','target_bbox_measurements.json'),
    @('inspection\reference_v3_axis_fit_independent.json','all_expression_canvas_fit.json'),
    @('inspection\source_sheet_crop_recommendations.json','source_sheet_crop_recommendations.json'),
    @('source_manifest.json','original_archive_file_mapping.json')
)
foreach($file in $files){Copy-Item -LiteralPath (Join-Path $work $file[0]) -Destination (Join-Path $production $file[1])}
$summary=Get-Content -LiteralPath (Join-Path $work 'qa_reference_v3\reference_size_summary_v3.json') -Raw | ConvertFrom-Json
$rows=@('Character,Width_Change_Percent,Height_Change_Percent,Scale_X_From_Original,Scale_Y_From_Original')
foreach($character in $summary.characters){
    $rows+=('{0},{1},{2},{3},{4}' -f $character.character,$character.width_change_percent,$character.height_change_percent,$character.output_scale_x,$character.output_scale_y)
}
[System.IO.File]::WriteAllLines((Join-Path $production 'reference_size_changes.csv'),$rows,[System.Text.UTF8Encoding]::new($false))
$readme=@'
NPC 크기 기준 적용본 v3 — 1024×2048

최종 기준
- 사용자가 키와 가로 폭을 조절한 All_Normal_Light.png 비교표를 최종 크기 기준으로 사용했습니다.
- 얼굴이 보는 방향에 따라 화면상의 얼굴 폭이 달라집니다. 이번 크기 기준은 사용자가 조절한 캐릭터 전체 외형입니다.
- 사용자가 선택한 "비교표의 가로 폭과 키를 모두 재현" 기준을 적용했습니다.
- Baruch와 Idro를 포함해 캐릭터별 가로 배율과 세로 배율을 각각 측정했습니다.

제작 방식
- 기존 기본 표정 미리보기와 사용자 비교표의 동일한 내부 특징을 다수 대조해 가로·세로 배율을 구했습니다.
- 최종 PNG는 확정 원본 이미지에서 직접 변환했습니다.
- 각 캐릭터의 머리, 얼굴, 몸통, 팔다리, 의상, 소품 전체에 같은 가로 배율과 같은 세로 배율을 적용했습니다.
- 캐릭터의 가로 배율과 세로 배율은 사용자 기준에 따라 서로 다를 수 있습니다.
- 한 캐릭터의 모든 표정에는 같은 가로·세로 배율 쌍을 적용했습니다. Rhoda 악기 변형도 같은 기준입니다.
- 의상, 표정, 자세, 원본의 투명도를 포함한 그림 내용은 원본에서 가져왔습니다.
- 자세와 표정 차이에 따라 실루엣 범위가 달라도 같은 캐릭터의 배율은 같습니다.

파일 구성
- 게임용 이미지: 투명 RGBA PNG, 모든 캔버스1024×2048.
- 기본13명 ×6표정 =78장, Rhoda 악기 변형6장 추가, 총84장.
- 캐릭터별 폴더 안에 번호_표정 파일명으로 정리했습니다.
- Rhoda/Instrument: 악기를 든6표정.
- Phoebe06은 원본 표정에 따라 Content입니다.
- Previews: 전체 기본 표정 비교와 캐릭터별6표정, 밝은/어두운 배경 JPG.
- reference_geometry_manifest.json: 각 파일의 원본 좌표, 가로·세로 배율, 위치 및 변환 기록.
- Production: 기준 측정, 크기 변화표, 원본 대응표, 변환 계획, 재현용 스크립트 및 검증 기록.

배치와 측정 범위
- 모든 이미지의 발 기준선은 위에서1968px, 수평 배치는 캔버스 중앙입니다.
- 비교표의 행·열 위치와 임의 여백 대신 최종 PNG에서 공통 기준선으로 정렬했습니다.
- 비교표의 배경/소매 등 투명 처리 흔적이 치수를 바꾸는 부분은 내부 특징 정합으로 크기를 측정하고 원본 그림을 유지했습니다.
- 그 때문에 가장자리 픽셀 범위가 비교표와 몇 픽셀 다를 수 있습니다. 세부 비교와 측정 오차는 Production의 검증 기록에 있습니다.
- 원본 시트는 부츠와 소품의 가장자리가 잘리지 않는 경계로 표정별로 분리했습니다.

원본 ZIP과 이전 결과 폴더/ZIP은 그대로 보존했습니다.
'@
[System.IO.File]::WriteAllText((Join-Path $OutputRoot 'README_KO.txt'),$readme,[System.Text.UTF8Encoding]::new($false))
Write-Output "Reference documentation and production records copied to $OutputRoot"
