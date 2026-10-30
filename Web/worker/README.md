# R2 자산을 사용하는 기존 Sites Worker

기존 비공개 Site의 `project_id`를 유지한다. Worker ESM 템플릿 계약에 맞춰 작은 정적 파일을 Worker 내부의 base64 맵으로 조립한다. 별도 ASSETS 바인딩은 사용하지 않는다. 원래 Unity URL은 바뀌지 않는다. 큰 가상 data 주소는 서버 Worker가 R2 청크에서 직접 이어 보내므로 브라우저 서비스 워커가 필요 없다.

## 조립

호스팅 설정의 권장 형태는 아래와 같다. 실제 `.openai/hosting.json` 변경은 배포 담당자가 수행한다. 비밀값은 이 파일에 넣지 않는다.

```json
{
  "project_id": "appgprj_6ad61df39e388191bf77382df5839c03",
  "d1": null,
  "r2": "BUCKET"
}
```

```powershell
node tools/build-worker.mjs --input web-host --output dist --manifest .openai/hosting.json --disable-uploads
node --test worker/server.test.mjs worker/build-worker.test.mjs
```

입력은 작은 호스트 파일과 `packaging-report.json`을 포함한 `web-host/`다. manifest는 `requiresServiceWorker:false`여야 한다. 출력은 비어 있거나 이 도구가 생성한 두 파일만 있어야 한다. 도구는 입력을 지우거나 수정하지 않는다. 출력에는 `server/index.js`와 `.openai/hosting.json`만 생성한다. `index.html`, `host.css`, `host.js`, 기존 호환용 `game-sw.js`, `build-manifest.json`, manifest가 지정하는 작은 loader를 내장한다. 현재 호스트는 manifest 설정에 따라 SW 등록을 건너뛴다. 각 파일의 원본 바이트·loader 주소 해시·manifest와 기존 SW의 버전 일치를 검증한다. 전체 바이너리나 청크는 Worker에 넣지 않는다.

`packaging-report.json.files[].chunks`에서 `STREAMED_ASSETS` 메타데이터를 조립한다. 보고서와 manifest 버전, 큰 Build 주소의 SHA 접두사, 청크 경로와 0000부터의 순서, 각 청크의 20MiB 상한, 청크 길이 합계와 전체 길이를 검증한다. manifest의 dataUrl에 대응하는 경로가 없으면 조립을 거부한다. 이미 검증·업로드한 R2 청크는 재업로드하지 않는다.

## 임시 업로드 계약

Sites가 `BUCKET` R2 바인딩을 연결해야 한다. 배포 담당자가 네이티브 Sites secret 설정으로 **`UDT3_UPLOAD_SECRET`**을 설정한다. 임의의 충분히 긴 값이어야 하며 코드상 최소 32자다. 비밀값을 소스·호스팅 설정·로그·브라우저 코드에 넣지 않는다.

- 메서드: `PUT` 또는 `POST`
- 주소: `/__udt3-upload/<원래 unity/... 상대 경로>`
- 인증 헤더: `X-UDT3-Upload-Token`에 해당 secret 값
- 무결성 헤더: `X-Content-SHA256`에 전송하는 **해당 파일 본문**의 소문자 SHA-256 64자리
- `Content-Length`: 실제 파일 길이, 1바이트 이상 20MiB(20971520바이트) 이하. `Content-Encoding`은 보내지 않는다.
- 허용 키: `unity/Build/<hash24>/<이름>.loader.js`, `.data.unityweb`, `.framework.js.unityweb`, `.wasm.unityweb` 또는 `unity/chunks/<hash24>-<4자리>.bin`. 쿼리나 경로 인코딩은 사용하지 않는다.

새 객체는 201, 동일 SHA·크기의 재시도는 200과 `alreadyPresent:true`, 같은 키의 다른 내용은 409다. 본문 SHA 불일치는 422, 크기 초과는 413이다. 저장은 R2의 `If-None-Match:*` 조건부 쓰기로 경쟁 중에도 기존 객체를 덮어쓰지 않는다. 헤더 검증 후 실제 본문 길이를 다시 확인하며, 검증된 SHA를 R2 checksum과 metadata에 저장한다.

직접 Build 파일의 hash24는 본문 SHA 앞 24자리와도 일치해야 한다. **청크 키의 hash24는 청크 본문이 아니라 원본 전체 Unity 파일의 해시다.** 따라서 청크의 `X-Content-SHA256`은 별도로 계산하며 파일명 해시로 대체하지 않는다. 원본 전체 파일은 20MiB 제한을 넘으면 올리지 않고 이미 패키징된 청크들만 올린다. 모든 물리 Unity Build 파일과 청크를 업로드하되 내장 loader의 중복 업로드는 필요 없다.

현재 Site의 비공개 플랫폼 접근제어도 유지해야 한다. 자동 업로더가 owner 세션을 사용하지 않는 경우 기존 Site의 service-access 자격증명이 별도로 필요할 수 있다. 이 Worker의 업로드 토큰은 Sites 접근제어 자격증명을 대신하지 않는다. 새 Site나 새 인증 시스템을 만들지 않는다.

## 읽기와 배포 검증

작은 framework/wasm과 직접 청크의 Unity `GET`은 R2 본문 스트림을 그대로 반환한다. 큰 가상 Build 주소는 `pull` 기반 ReadableStream으로 R2 청크를 하나씩 읽고 원래 순서로 반환한다. 전체 파일을 메모리에 모으지 않는다. 각 R2 객체의 길이·실제 읽은 청크 길이·최종 총길이를 검증한다. 누락·길이 초과·잘림·R2 오류는 스트림 오류로 전달하며 정상 종료로 숨기지 않는다. 클라이언트 취소 시 현재 reader를 취소하고, 대기 중 R2 get이 뒤늦게 끝나도 그 본문을 닫는다. Cloudflare에서는 FixedLengthStream으로 전체 Content-Length를 유지한다. `HEAD`는 총길이와 빈 본문을 반환하고 가상 파일의 R2 청크를 읽지 않는다.

압축된 `.unityweb`는 Unity loader가 해제하므로 `Content-Encoding`을 붙이지 않는다. content-hash 자산은 private immutable/no-transform 캐시, 버전이 바뀌는 호스트·manifest·SW는 no-store다. 없는 Unity 주소는 HTML 대신 404를 반환한다. GET/HEAD 외 일반 메서드는 405다.

1. 업로드 후 각 키의 GET SHA·길이와 HEAD 길이를 원본과 비교한다. 큰 가상 Build 주소의 서버 GET SHA와 HEAD 총길이도 패키징 보고서와 대조한다. Worker가 기존 R2 청크로 재구성하므로 큰 단일 R2 객체는 필요 없다.
2. 비인증 요청으로 `/`, 실제 `unity/chunks/...`, 실제 `unity/Build/...` 주소가 비공개 접근제어를 받는지 확인한다. Worker 자체는 GET 인증을 구현하지 않고 Sites의 기존 접근제어를 사용한다.
3. 같은 Site에서 브라우저 플레이, 소리 준비, 저장과 재개, 완료 화면을 확인한다. R2 바인딩·실제 업로드·배포 후 접근제어는 로컬 모의 테스트만으로 확정되지 않는다.
4. 업로드 완료 후 **같은 입력과 manifest로 `--disable-uploads`를 추가해 재조립하고 배포**한다. 올바른 토큰을 보내도 업로드 주소가 404인지 확인하고 임시 secret을 삭제한다. 읽기 경로와 R2 객체는 유지한다.
5. 후속 업데이트는 이전에 배포한 가상 routes와 새 routes의 합집합을 Worker의 STREAMED_ASSETS에 유지하고, 그 routes가 참조하는 예전·신규 R2 청크와 content-hash Build 객체도 보존한다. 현재 조립 도구는 입력 보고서의 routes만 내장하므로 후속 배포 전에 보존 대상 보고서의 합집합을 준비해야 한다. 기존 SW를 사용 중인 탭도 지원하는 동안 이전 청크 주소를 유지한다. 플레이 중인 탭을 자동 중단·새로고침하지 않는다.

R2 조건부 쓰기와 SHA checksum 동작은 [Cloudflare 공식 Workers API](https://developers.cloudflare.com/r2/api/workers/workers-api-reference/), 고정길이 스트림은 [Cloudflare FixedLengthStream 문서](https://developers.cloudflare.com/workers/runtime-apis/streams/transformstream/#fixedlengthstream)를 기준으로 했다.
