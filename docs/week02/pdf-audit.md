# 2주차 PDF 원문 대조 — 2026-10-20

원본: `2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf`, 총 35쪽. 전체 텍스트와 34쪽 원본 화면을 확인했다. 아래는 PDF 순서의 요구사항과 현재 증거다. 완료 시점을 소급하거나 실제 수행하지 않은 UI 절차를 완료로 표시하지 않는다.

| PDF 쪽 | 내용 | 대조 결과 |
|---|---|---|
| 1–2 | 표지·목차, 개인 주제/아트 | README에 네온 아레나·도형 아트 기획 기록 |
| 3–4 | 웹 렌더링·URP 개념 | 프로젝트는 URP 2D + WebGL2 사용. WebGPU 실험 기능은 요구사항 아님 |
| 5–6 | Unity 6000.6.x, VS Code, Universal 2D, 폴더명 | 6000.6.4f1, VS Code 설치, WEB2D_20201000_PROJECT 확인. 최초 생성 화면의 AI/CLI 체크 해제 여부는 기록 없음 |
| 7–8 | 편집기 UI, VS Code에서 루트 열기, gitignore | Unity UI 확인, VS Code에서 실제 프로젝트 루트 및 index.html 열기 확인. gitignore 적용 |
| 9 | Visible Meta Files / Force Text | VersionControlSettings와 EditorSettings 값 확인. 해당 설정창 직접 확인 증거는 없음 |
| 10 | 빌드 전 GitHub 동기화, 필수 폴더 | 저장소에 Assets/Packages/ProjectSettings 포함, Library/Temp 미추적. VS Code에서 초기 커밋을 수행한 순서는 증명하지 않음 |
| 11–13 | Starter 임포트, Step 1–3, TMP, 저장 | 생성된 태그·스프라이트·프리팹·씬, 원본 스크립트와 TMP 확인. 기존 실행/생성 기록 참고 |
| 14 | Play, 이동·자동전투·HUD·게임 오버·Restart | 기존 실제 Editor/Web 실행과 캡처 확인 |
| 15–17 | Texel/World Unit/Screen Pixel, PPU | 64px / PPU64 = 1unit. 카메라 Size7, 높이720px에서 약51.4px. PDF 128px는 예시 |
| 18–21 | Player/Enemy/Projectile/Camera/Canvas Inspector | Inspector 직접 선택·확인 및 캡처 완료. [컴포넌트 검토](component-review.md) |
| 22 | 적1 → Player2 → Projectile3 → Overlay UI | 씬·프리팹 설정과 README 설명 확인 |
| 23–27 | Web 모듈, Desktop Development 프로필, Build And Run | 실제 GUI 프로필/씬 목록 캡처 및 129.741초 성공 로그. BuildWebWeek02 폴더 생성 |
| 28–30 | 빌드 구조·Editor와 Web 차이·자동 브라우저 | wasm/data/framework.js/loader.js, 자동 로컬 실행 및 게임 오버/Restart 확인 |
| 31 | VS Code Live Server로 기존 빌드 실행 | 이번에 실제 Live Server 명령 실행. 127.0.0.1:5500/BuildWebWeek02/index.html에서 게임과 시간 진행 확인, 캡처 추가 |
| 32 | 개발과 웹 확인 시점 | README 실행 안내에 구분 |
| 33 | 주차별 기록, ZIP 백업, README 양식 체크 | 기존 1–15주 누적 구조, 필수 3폴더 ZIP 무결성 검사 기록, 제공 README 양식과 대조 |
| 34 | PPU32와 Scale2 변경, 두 실행 화면 캡처·차이 설명 | 실제 Play 2장 추가 완료: PPU32/Scale1 7초, PPU64/Scale2 6초. 기본값 복원 확인 |
| 35 | 문제 발생 시 대응 | TMP·씬 저장·HTTP 서버·압축·대용량 제외 대응 기록 |

## 이번에 보완한 항목

PDF 31쪽 Live Server 실행을 추가했다. 확장 `ritwickdey.LiveServer` 5.7.10이 이미 설치되어 있었다. VS Code에서 프로젝트 루트와 `BuildWebWeek02/index.html`을 열고 명령 팔레트의 **Live Server: Open with Live Server**를 실행했다. 빌드하지 않고 Chrome에서 게임을 불러왔으며 캡처에서 생존 시간 2초를 확인했다.

![Live Server 실행](screenshots/week02-live-server.png)

## 이전 미완료 항목 보완 완료

- [x] 18–21쪽: 오브젝트/프리팹을 직접 선택하여 Inspector 확인 및 캡처.
- [x] 34쪽: PPU32/Scale1과 PPU64/Scale2에서 각각 Play 실행 화면 캡처 후 기본값 복원.

[Inspector 증거](component-review.md), [실제 Play 비교와 설명](README.md#pdf-34쪽-실제-play-비교-2026-10-20-추가-완료).

메인 창 포커스를 다시 잡은 뒤 좌표 선택이 정상 작동했다. 패키지 경고는 사용하지 않는 인앱결제 패키지 4.15.0의 지원 종료 안내였으며 해당 의존성을 제거했다. 기존 실패 기록을 없었던 일로 처리하지 않고, 후속 실제 수행 증거로 미완료 항목을 닫았다.

**판정: 원문 대조와 남은 두 실습 완료.** 최초 프로젝트 생성 및 Git 커밋의 과거 클릭 순서는 소급해서 증명하지 않는다.
