"""Read-only inventory of existing Unity tests and evidence; no game data changes."""
from pathlib import Path
import json
import re
from collections import Counter

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent


def build():
    entries = []
    scenes = sorted(p.as_posix() for p in (ROOT / 'Assets/_UDT3/Scenes').glob('*.unity'))
    overrides = {
        '최신 생활·C01~C18 통합 테스트': ('HalfMonthFull18PlayTest', '최신 통합', '생활480활동·Core18·저장/재개/복귀. 프롤로그 이후 기술 테스트.', 'life_phase7_full18_owner.json'),
        '최신 생활·C01 C02 통합 테스트': ('HalfMonthPhase7SeedPlayTest', '부분 통합', 'C01/C02 여름 Seed 달력. 전체18Core 검수와 구분.', 'life_phase7_seed_owner.json'),
        '최신 생활·C01 통합 테스트': ('HalfMonthPhase7PlayTest', '부분 통합', '이전 C01 생활 연결 기준선.', 'life_phase7_owner.json'),
        '최신 C01 C02 통합 테스트': ('CorePhase7PlayTest', '부분 통합', '생활 없는 C01/C02 정본 검수.', 'core_phase7_owner.json'),
        '기억 전투 T01 테스트 (독립·저장 없음)': ('MemoryCombatPlayTest', '독립 전투', '예시8카드·7턴·5결과. 생활 획득/전투 저장/보상 미연결.', '저장 없음'),
        '가이오 첫 방문 테스트 실행': ('GaiusFirstVisitPlayTest', 'NPC/방문', '가이오 첫 일반 방문·생활 복귀·별도 저장 검수.', 'gaius_first_visit_slot0.json'),
        '가이오 전체 대화 원고 검토': ('GaiusDialogueRehearsal', '원문 확인', '읽기/원문 검토 도구. 플레이 시스템 완성 검증과 구분.', '저장 없음'),
    }
    for src in sorted((ROOT / 'Assets/_UDT3/Scripts/Editor').glob('*.cs')):
        text = src.read_text(encoding='utf-8-sig')
        scene = re.search(r'(?:const string ScenePath|const string ScenePath\s*)\s*=\s*"([^"]+)"', text)
        slot = re.search(r'(?:const string SaveFileName)\s*=\s*"([^"]+)"', text)
        for match in re.finditer(r'\[MenuItem\("(UDT3/Play Tests/[^"]+)"\s*([,)])', text):
            if match[2] == ',':
                continue  # validation methods, not launch commands
            menu = match[1]
            if '초기화' in menu:
                continue
            name = menu.split('UDT3/Play Tests/', 1)[1]
            scene_path = scene[1] if scene else ''
            save = slot[1] if slot else '실행 소스에서 확인'
            group = 'NPC/방문' if any(x in name for x in ['NPC', '가이오', '방문']) else '생활/시간'
            scope = '기존 전용 테스트. 자연 본편 진행과 별도 검수 범위를 구분합니다.'
            if 'Stage1' in name:
                scope = '별도 관계/상황 fixture. 자연적인 Stage 승급 완료를 뜻하지 않습니다.'
            if '원문' in name or '원고' in name:
                group, scope = '원문 확인', '읽기/원문 검토 도구. 플레이 시스템 완성 검증과 구분.'
            if '책 구입' in name:
                scope = '별도240G fixture·방문 거래·수련 해금·중복 정산/재개.'
            if name.startswith(('C03 ', 'C04 ', 'C05 ')):
                group = '고정 Packet 검수'
                scene_path = ''
                scope = 'Tools의 고정 JSON packet을 읽습니다. .asset 편집 결과는 이 메뉴에 반영되지 않습니다. 데이터 탭의 선택 Core 테스트를 사용하세요.'
            if name in overrides:
                scene_name, group, scope, save = overrides[name]
                scene_path = f'Assets/_UDT3/Scenes/{scene_name}.unity'
            entries.append(dict(title=name, menu=menu, scene=scene_path, category=group, scope=scope,
                                save=save, source=src.relative_to(ROOT).as_posix()))
    entries.sort(key=lambda e: (0 if e['category'] == '최신 통합' else 1, e['category'], e['title']))
    evidence = []
    for path in (ROOT / 'Tools').rglob('*'):
        if not path.is_file() or path.suffix.lower() not in {'.md', '.txt', '.json', '.log', '.png', '.csv', '.html'}:
            continue
        if any(part in {'node_modules', 'qa-deps', '.git', 'before', 'baseline-v01'} for part in path.parts):
            continue
        if path.parent == OUT:
            continue
        rel = path.relative_to(ROOT).as_posix()
        evidence.append(dict(path=rel, family=path.relative_to(ROOT / 'Tools').parts[0],
                             extension=path.suffix.lower(), bytes=path.stat().st_size))
    evidence.sort(key=lambda e: e['path'])
    catalog = (ROOT / 'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset').read_text(encoding='utf-8-sig')
    modes = Counter()
    for block in re.split(r'^  - activityId:', catalog, flags=re.M)[1:]:
        mode = re.search(r'modeId:\s+value: (\S+)', block)
        if mode:
            modes[mode[1]] += 1
    def report(path):
        p = ROOT / path
        return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else {}
    inventory = dict(schemaVersion=1, reviewedDate='2026-10-07', entries=entries, evidence=evidence,
                     sceneCount=len(scenes), activityCounts=dict(modes),
                     full18=report('Tools/W5W6Production_20261007/evidence/final-full18-play-report.json'),
                     calendar=report('Tools/W5W6Production_20261007/evidence/calendar-pass.json'))
    OUT.mkdir(exist_ok=True)
    (OUT / 'inventory.json').write_text(json.dumps(inventory, ensure_ascii=False, indent=2), encoding='utf-8')
    lines = [
        'UDT3 Unity 테스트 자료 분석 · 2026-10-07',
        '현재 프로젝트의 씬/메뉴/데이터/기존 검증 기록을 조사했습니다. 발견한 기존 PASS는 이번에 재실행한 PASS와 구분합니다.',
        f'실행 메뉴 {len(entries)}개 / 기존 전용 씬 {len(scenes)}개 / 근거 파일 {len(evidence)}개',
        '', '1. 최신 통합: Full18',
        '120반달·480활동·18Core·방법 이후18회 실제 Play 재시작·생활 복귀의 최종 기록 PASS.',
        'Seed 달력1024개·43292검사·구달력11283검사. 이 수는 현재 저장된 검사 기록입니다.',
        'Full18 완주는 생활과 코어의 기술 통합이며 전체8모드·관계·기억·전투·엔딩 완성이 아닙니다.',
        '', '2. 생활 데이터', str(dict(modes)),
        'WORK/REST_FRIEND/EXPLORE/REQUEST_WORK 실행카드0. Mode와 비용표의 존재를 콘텐츠 구현으로 계산하지 않습니다.',
        '', '3. NPC 테스트',
        '첫 방문/Stage0/자동 선정/업무 도입/부재/책 거래/Stage1을 각각 확인할 수 있습니다.',
        'Stage1 테스트는 명시적 fixture이며 자연 승급 경로를 검증하지 않습니다.',
        '상황 fixture는 실제 날씨·업무·참석 상태를 생성한 증거가 아닙니다.',
        '', '4. 전투',
        'T01은 독립 예시8카드·7턴·3축·5결과 테스트입니다. 본편 획득/편성/조우/저장/정산은 별도입니다.',
        '', '5. 원문과 packet',
        '원문 브라우저는 내용 확인 도구입니다. C03~C05 packet 검수는 해시 고정 JSON을 읽습니다.',
        '사용자가 편집한 Core asset은 새 작업실의 선택 Core 테스트에서 실행합니다.',
        '', '6. 편집/테스트 순서',
        'UDT3 > 테스트 작업실 → 데이터 편집 → Core/생활/달력 자산 선택 → 수정 → 선택 자산 저장 → Play.',
        '씬 열기 버튼으로 Hierarchy/Inspector/Scene에서 기존 테스트 씬을 직접 편집합니다.',
        'Play 중 작업실 데이터 편집은 읽기 전용입니다. Stop 후 수정하고 재실행합니다.',
        '선택 Core 테스트는 Technical/TestWorkbench 전용 슬롯만 사용하고 새 검수 시 이전 슬롯을 백업합니다.',
        '원문 확인/JSON 자료는 근거 탭에서 외부 편집기로 열 수 있습니다.',
        '체감 메모는 Tools/TestWorkbench_20261007/review-notes.json에 저장합니다.',
        '', '7. 검증 범위',
        '작업실의 현재 데이터 검사는 구조 검사이며 기존 정본 해시 승인/전경로/실기기 QA를 대신하지 않습니다.',
        '과거 audit 중에는 자산 재생성/Unity 종료를 수행하는 것이 있습니다. 작업실은 이들을 자동 실행하지 않습니다.',
        '', '전체 실행 메뉴',
    ]
    for e in entries:
        lines.extend([f"[{e['category']}] {e['title']}", f"  씬: {e['scene'] or 'Play 시 동적 생성'} / 저장: {e['save']}", f"  범위: {e['scope']}", f"  소스: {e['source']}"])
    (OUT / 'ANALYSIS.txt').write_text('\n'.join(lines), encoding='utf-8')
    print(json.dumps(dict(menus=len(entries), scenes=len(scenes), evidence=len(evidence), activities=dict(modes)), ensure_ascii=False))


if __name__ == '__main__':
    build()
