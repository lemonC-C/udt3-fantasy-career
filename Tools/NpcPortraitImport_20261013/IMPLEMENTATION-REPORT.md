# NPC 최종 이미지 Sprite 등록·기본 표정 연결 — 2026-10-13

Owner 공급: `N:/개인/0게임개발/UDT3/Art/NPC/NPC_1024x2048_최종본_20261011/NPC_ReferenceMatched_1024x2048_v3_20261011`.

작업 범위는 실제 NPC 그림을 프로젝트에 넣고 기존 발화자 이미지 경로에 연결하는 것이다. 기본13명×6표정78장과로다악기형6장, 등록목록의 PNG84장을 `Assets/_UDT3/Art/NPC/ReferenceV3_20261011`에 복사했다. 첫 표정 `01_Normal`13장을 NPC미디어와 본편씬의Actor에 연결한다. 대사별 표정 자동변환·새대사/ID·새그림·리터치는 추가하지 않는다.

## 인물 매핑

현행 `Resources/RoutineDialogues/*FirstVisit.json`의NPC ID/화자명과미디어/Actor13명ID를직접대조했다.

| 기존 NPC ID | 인물 | 기본 PNG |
| --- | --- | --- |
| NPC_CHIEF | 이드로 | Idro/Idro_01_Normal.png |
| NPC_GUARD | 브나야 | Benaya/Benaya_01_Normal.png |
| NPC_SCRIBE | 바룩 | Baruch/Baruch_01_Normal.png |
| NPC_STOREKEEPER | 요안나 | Yoanna/Yoanna_01_Normal.png |
| NPC_MERCHANT | 루디아 | Lydia/Lydia_01_Normal.png |
| NPC_HERBALIST | 뵈뵈 | Phoebe/Phoebe_01_Normal.png |
| NPC_INNKEEPER | 마르다 | Martha/Martha_01_Normal.png |
| NPC_BLACKSMITH | 후람 | Huram/Huram_01_Normal.png |
| NPC_TAILOR | 다비다 | Davida/Davida_01_Normal.png |
| NPC_INSTRUCTOR | 디도 | Dido/Dido_01_Normal.png |
| NPC_HUNTER | 에단 | Ethan/Ethan_01_Normal.png |
| NPC_MUSICIAN | 로다 | Rhoda/Rhoda_01_Normal.png |
| NPC_COACHMAN | 가이오 | Gaio/Gaio_01_Normal.png |

## 원본 보존과 현행 파일 우선

PNG84/84은RGBA1024×2048이며완전투명영역과실제내용이존재한다. 원본과복사본의바이트/SHA256이모두같다. 공통캔버스·인물별키/가로폭·발기준선과표정별그림내용을자르거나정규화하지않는다.

옛`package_file_manifest.json`의SHA와현재Owner폴더가다른4파일(Gaio01Normal,Rhoda01Normal/02Happy/03Sad)은현재파일을그대로사용했다. Rhoda기본01–03은현재악기버전과동일한내용이다. 등록목록외Instrument폴더의Rhoda이전무악기별명3개·PSD·미리보기·제작스크립트는원본위치에보존하고게임에중복등록하지않았다. 옛SHA나미리보기로현재그림을되돌리지않았다. 모든현행SHA와옛SHA차이·추가파일목록은import-manifest.json에기록한다.

## Sprite 설정과 연결

SpriteSingle,전체캔버스FullRect,최대2048,sRGB,원본Alpha/투명처리,비압축,밉맵없음,Bilinear/Clamp,중앙pivot으로등록한다. 전체1024×2048을그대로사용하여서로다른인물의높이/폭비율을유지한다. 표정이미지들은준비만하고현재기본Normal만활성화한다. 모바일Atlas/메모리/압축최적화와대사별표정연출은후속범위다.

`NpcPresentationMedia.asset`의13portraitSprite와`Scenes/GameFlow/04_InGame.unity`의13FlowNpcActor.portrait을같은각인물기본Sprite로연결했다. 두파일을백업과바이트대조하여각13개이미지참조외배경·계절·음악·씬객체·디자인과CRLF까지변경없음을확인했다. 새GUID84개는서로중복없고기존Assets와충돌없다. 기존정본NPC Stable ID는추가/변경하지않았다.

런타임코드는이번에수정하지않는다. 기존이드로온보딩/일반방문/코어의이미지조회와발화별표시/숨김을사용한다. 실제이드로그림을포함한13명기본그림이연결되면서이전‘그림미등록/이미지준비중’설명은등록전이전기록이된다.

## 검수

독립파일검수: PNG84원본바이트/SHA·등록목록·GUID84무충돌·13Canonical 매핑·Media/Actor각13연결·각13참조외byte변경없음·4현행SHA차이/추가3원본보존 PASS.

실제Unity검수는새이미지폴더/미디어/씬을격리프로젝트에복사해Importer값·Sprite참조·13방문발화이미지·비발화숨김·온보딩/기타대표실이미지와두가로해상도를확인한다. 이전온보딩9경로342줄과전체현금/생활/Core검수는반복/합산하지않는다. Owner운영Play/저장에자동접근하지않는다.

검수 상태: **실제Unity6,822 assertion PASS**(반복상태/배치검사 포함한수). 실제engine에서84Sprite Single·4꼭짓점FullRect·1024×2048·원본Alpha·비압축·GUID/fileID를확인했다. 13기본media/Actor와Core공유actor참조13개가정확하며13일반방문62줄·13선택숨김·이드로온보딩대표1경로37줄에서실제그림·NPC발화only·주인공/지문/선택숨김을확인했다. 911×512/800×450의대표PNG14장(온보딩NPC/지문/주인공/선택,이드로/뵈뵈/가이오방문)을검수했고Root도작은화면의실제3NPC그림을직접확인했다.

검수폴더evidence/npc-portrait-import-play-report.json·importer-engine-report.json과14PNG를보관한다. 독립파일검수는source-read-audit.json에1,536항목PASS로기록한다. 검수에사용한Main/격리6파일과84PNG일치·원고/실행비용/보상/달력/보호저장무변경·최종컴파일/실행오류0·격리Unity종료를확인했다. 최초임시검수기Chief API이름오타CS1061은수정후재실행했고native-portrait-01.log를삭제하지않고최종02로그와보관한다. 원본PNG중alpha최대253/254인그림도있어인위적으로불투명픽셀을만들지않고투명영역/내용존재/원본Alpha보존으로확인했다.

SaveVersion17·W7진행중·확정완료7/13=53.85% 유지. 이번이미지등록은W7전체완료나표정/애니메이션/대화창줄바꿈전체개선완료를뜻하지않는다.
