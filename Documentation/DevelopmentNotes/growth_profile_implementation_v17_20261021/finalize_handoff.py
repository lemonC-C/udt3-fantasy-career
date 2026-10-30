"""Finalize only the newly added v17 notes, preserving older text and line endings."""
from pathlib import Path

root = Path('N:/개인/0게임개발/UDT3')
url = 'https://app.notion.com/p/3ff5072731a7819883d7da24195ac660'
changes = {
    '실제 UI6종 대조 뒤 수련 XP 토큰의 기존 줄바꿈 오류를 수정했고 최종 재검수 중이므로 최종 화면PASS·캡처·노션URL은 위 보고와 최종 검증JSON에서 확인한다.':
        '실제 UI6종을 대조하고 수련·수업의 기존 줄 겹침을 수정한 뒤 두 회차 화면을 다시 확인했다. 제한 화면 검사이며 자연 육성·전체C01·배포본 완주 검증은 아니다.',
    '실제 UI6종을 대조했고 수련XP 토큰의 기존 줄바꿈 오류는nowrap/폭반올림 보정 후 최종 재검수 중이다. 최종 화면PASS와 증거·새 노션 링크를 이 인계에서 먼저 단정하지 않는다.':
        '실제 UI6종을 대조했고 수련·수업 수치의 기존 줄바꿈 오류를nowrap/폭반올림 보정 후 두 회차에서 재확인했다. 실제1280×720의 한 줄 겹침은 해소됐다. 일부 글리프 경계 플래그는 남아 있으므로 기하 검사 전항목PASS로 과장하지 않는다.',
    '최종 검증JSON·화면 마감·최신 노션 연결은 담당자의 최종 갱신 결과를 따른다.':
        '최종 상태는 위 검증JSON과 native_ui_review.json·post_ui_source_manifest.json을 따른다. 최신 노션: ' + url + ' .',
    '최신 v17 노션URL은 최종 보고의 연결을 확인하세요.':
        '최신 v17 노션: ' + url + ' .',
    '두 프로필 필드가 실제로 모두 없는 진짜≤21만Legacy로 읽는다.':
        '기존 지원 형식3~21에서 두 프로필 필드가 실제로 모두 없고 기존 검증을 통과한 저장만Legacy로 읽는다.',
    '실제 구≤21의 원문에 두 필드가 모두 없을 때만Legacy를 연결하고,':
        '기존 지원 형식3~21의 원문에 두 필드가 모두 없고 기존 검증도 통과할 때만Legacy를 연결하고,',
}
for name in ['HANDOFF_20261021.md', 'PROJECT_CONTEXT.md', 'NEW_CHAT_START_20261021.txt']:
    p = root / name
    raw = p.read_bytes()
    bom = b'\xef\xbb\xbf' if raw.startswith(b'\xef\xbb\xbf') else b''
    text = raw[len(bom):].decode('utf-8')
    count = 0
    for old, new in changes.items():
        count += text.count(old)
        text = text.replace(old, new)
    line_end = '\r\n' if '\r\n' in text else '\n'
    at = text.index(line_end + line_end) + 2 * len(line_end)
    text = text[:at] + '최신 노션 정본: ' + url + line_end + line_end + text[at:]
    p.write_bytes(bom + text.encode('utf-8'))
    print(name + ': v17 updates=' + str(count))
