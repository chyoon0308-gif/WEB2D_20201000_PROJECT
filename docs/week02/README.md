# 2주차 — 프로젝트 준비 & 웹 빌드

> 컴퓨터그래픽스(2) · 2026학년도 2학기 · 최도현 교수  
> 작성자: 20201000 / 윤치혁  
> 최종 수정일: 2026-10-02

## 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 프로젝트명 | `WEB2D_20201000_PROJECT` |
| 개인 게임 주제 및 아트 | 선정 대기 |
| 장르 | 2D 탑뷰 서바이벌 액션 (뱀서라이크) |
| 플랫폼 | Web (WebGL 2) |
| 조작 | WASD / 방향키 이동, 자동 공격 |
| 기본 샘플 | 원형 플레이어가 적을 피하면서 자동 공격으로 생존하는 게임 |

## 2. 개발 환경

| 항목 | 내용 |
|---|---|
| OS | macOS (Apple Silicon) |
| Unity | 6000.6.4f1 + Web Build Support |
| 템플릿 | Universal 2D |
| 렌더링 | URP 17.6.0 / 2D Renderer |
| 입력 | Input System 1.20.0 |
| UI | uGUI 2.6.0 + TextMesh Pro (Essential Resources) |
| 편집기 | Visual Studio Code |

## 3. 프로젝트 초기 세팅

- [x] 제공 ZIP과 Starter Project v8 내용 확인
- [x] Unity 에디터 및 Web Build Support 설치
- [x] `WEB2D_20201000_PROJECT` 이름으로 Universal 2D 템플릿 프로젝트 생성
- [x] Starter 코드 임포트 및 컴파일 확인 (에러 없음)
- [x] Visible Meta Files / Force Text 확인 (`m_SerializationMode: 2`)
- [x] `CG2 Starter → Step 1` 태그 등록 (Player / Enemy / Projectile)
- [x] `CG2 Starter → Step 2` 스프라이트 생성 (PPU 64)
- [x] TMP Essential Resources 임포트 (`Assets/TextMesh Pro/`)
- [x] `CG2 Starter → Step 3` 씬 구성 후 `Assets/StarterProject/Scenes/SampleScene.unity`로 저장
- [x] Play: WASD/방향키 이동, 자동 공격, 적 스폰 확인
- [x] HP/EXP, 점수, 레벨, 생존 시간 표시 확인
- [x] 게임 오버와 Restart 확인

### 씬 구성 요약 (제공 빌더 코드 기준)

| 오브젝트 | 구성 / 역할 |
|---|---|
| Player | SpriteRenderer(Order 2), Rigidbody2D, CircleCollider2D(r=0.45), PlayerController, HitReceiver, Health, WeaponController |
| Enemy | SpriteRenderer(Order 1), Rigidbody2D, CircleCollider2D(r=0.4), EnemyAI, HitReceiver, Health |
| Projectile | SpriteRenderer(Order 3), Rigidbody2D, CircleCollider2D(Trigger, r=0.12), Projectile |
| Main Camera | Orthographic Size 7, 어두운 남색 배경, CameraFollow |
| Canvas | Screen Space - Overlay, HP/EXP Slider, TMP 점수·레벨·시간, GameOverPanel, RestartBtn, HUD |

렌더링 순서는 배경 → 적(1) → 플레이어(2) → 투사체(3) → Overlay UI이다.

## 4. 웹 빌드 확인

- [x] Web 플랫폼으로 전환하고 SampleScene을 빌드 씬에 포함
- [x] Development Build, Compression Disabled 설정 (로딩바 멈춤 방지)
- [x] `Builds/Web/`에 빌드
- [x] 로컬 HTTP 서버로 실행해 이동, 전투, 게임 오버, 재시작 확인

| 측정 항목 | 결과 |
|---|---|
| 빌드 소요 시간 | 236.3초 (Unity BuildReport 기준, 최초 빌드) |
| 빌드 크기 | 약 107MB (`Web.wasm` 96.5MB, `Web.data` 14.8MB; Development 빌드) |
| 브라우저 / 버전 | Chromium 152 (Claude 데스크톱 앱 내장 브라우저), `WebGL 2.0 (OpenGL ES 3.0 Chromium)` |
| 정상 실행 여부 | 정상 실행됨 |
| 실행 결과 | 첫 판은 이동 없이 16.2초 생존, Score 20으로 게임 오버 |

| 게임 시작 (8초, 자동 공격으로 Score 10) | 게임 오버 |
|---|---|
| ![web start](screenshots/web_play_start.png) | ![web gameover](screenshots/web_gameover.png) |

| Restart 직후 (0s, HP 가득 참) | D키를 1.2초 누른 뒤 (플레이어가 오른쪽으로 이동, 카메라가 뒤따라옴) |
|---|---|
| ![move before](screenshots/web_move_before.png) | ![move hold D](screenshots/web_move_holdD.png) |

Editor Play는 개발 중 로직을 빠르게 확인하는 데, Web 빌드는 브라우저 환경과 성능을 확인하는 데 사용한다.
빌드 산출물은 Git 추적에서 제외한다. `index.html`을 직접 열면(`file://`) 동작하지 않으므로 로컬 HTTP 서버로 실행했다.
캔버스 캡처를 위해 빌드된 `index.html`의 config에만 `webglContextAttributes: { preserveDrawingBuffer: true }`를 추가했다. 게임 동작에는 영향이 없다.

## 5. PPU 32 vs Transform Scale 2 (PDF 34쪽 문제)

`spr_player.png`는 64×64px, 기본 PPU는 64, Scale은 1이다. 카메라 Orthographic Size는 7이며 1280×720으로 캡처했다(세로 14 unit = 720px, 1 unit ≈ 51.4px).
초록 원은 CircleCollider2D의 실제 충돌 범위를 표시한 것이다. 오른쪽의 빨간 원은 크기 비교용 적 프리팹으로, 변경하지 않았다.

| 기준 (PPU 64, Scale 1) | A: PPU 32 | B: Scale 2 |
|---|---|---|
| ![baseline](screenshots/baseline.png) | ![ppu32](screenshots/ppu32.png) | ![scale2](screenshots/scale2.png) |

Unity에서 직접 측정한 값:

| 조건 | PPU | Scale | 스프라이트 폭(월드) | 화면상 폭 | 콜라이더 반지름(월드) |
|---|---:|---:|---:|---:|---:|
| 기준 | 64 | 1 | 1.00 unit | 51.4px | 0.45 unit |
| A | 32 | 1 | 2.00 unit | 102.9px | 0.45 unit |
| B | 64 | 2 | 2.00 unit | 102.9px | 0.90 unit |

**차이점**

- 스프라이트 월드 크기 = 텍스처 픽셀 ÷ PPU × Scale이므로, 두 조건 모두 화면에 보이는 크기는 똑같이 2배가 된다.
- **PPU 32**는 스프라이트 에셋 자체(1 unit에 몇 픽셀을 넣을지)를 바꾼다. 그래서 그림만 커지고 콜라이더 반지름은 0.45 그대로다. 겉보기보다 충돌 범위가 훨씬 작아져서, 적이 그림에 겹쳐도 맞지 않는 상태가 된다. 또한 이 스프라이트를 쓰는 모든 오브젝트에 같이 적용된다.
- **Scale 2**는 오브젝트의 Transform을 바꾼다. 그래서 콜라이더(0.90)와 자식 오브젝트도 함께 커지고, 그림과 충돌 범위가 그대로 맞는다. 이 오브젝트 하나에만 적용된다.
- 둘 다 64px 텍스처를 약 103px로 늘려 그린다(Point 필터). 그래서 확대 비율이 정수가 아니어서 생기는 픽셀 계단 현상이 기준보다 더 눈에 띈다.

- [x] PPU 32 실제 실행 및 캡처
- [x] Scale 2 실제 실행 및 캡처
- [x] 실제 화면·충돌 범위 차이 관찰 기록
- [x] 기본 설정 복원 (PPU 64 / Scale 1, 씬은 저장하지 않음)

캡처는 `Assets/Editor/Week02Tasks.cs`의 `CapturePpuComparison()`을 배치 모드로 실행해 만들었다.

## 6. GitHub 업로드 및 백업

- [x] `.gitignore`에 Library, Temp, Obj, Logs, UserSettings, 빌드 출력 제외 규칙 적용
- [x] 제공 스크립트 및 `.meta` 보존
- [x] `Assets/`, `Packages/`, `ProjectSettings/` 포함
- [x] 추적 파일 중 100MB 초과 파일 없음 (Builds/의 96MB wasm은 제외됨)
- [ ] 완료된 2주차 프로젝트의 Assets / Packages / ProjectSettings를 ZIP으로 백업 (`Backups/`, 로컬 전용)
- [ ] 4주차 재사용을 위한 완료 커밋/태그 기록

## 7. 트러블슈팅 기록

| 문제 | 원인 / 대응 | 상태 |
|---|---|---|
| TMP 텍스트 폰트가 비어 있음 (`m_fontAsset: {fileID: 0}`) | TMP Essential Resources가 없는 상태에서 Step 3을 실행함 → 리소스 임포트 후 Step 3 재실행 | 해결 |
| 배치 모드에서 `ImportPackage`가 반영되지 않음 | 패키지 임포트가 비동기로 동작해 `-quit` 전에 끝나지 않음 → unitypackage(tar.gz)를 풀어 GUID·`.meta`를 그대로 복원 | 해결 |
| 콘솔에 Bloom 셰이더 stripped 로그 | 2D 씬에서 사용하지 않는 포스트프로세싱 셰이더가 빌드에서 제외된 것으로, 게임 동작에는 영향 없음 | 확인 |
| HUD 텍스트가 화면 중앙 근처에 표시됨 | Starter 빌더의 TMP RectTransform 앵커가 중앙 기본값임 (PDF 캡처와 동일). 원본 유지 | 확인 |
| PDF/README 버전 차이 | 수정 PDF의 6000.6.x 기준 사용 | 방침 확정 |

## 8. 참고 자료

- 2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf
- 제공 `2주차 README.md`, `2주차 .gitignore`, `2주차_StarterProject_v8.unitypackage`
- `Assets/StarterProject/README_StarterProject.md`
- `Assets/StarterProject/Scripts/Editor/StarterSceneBuilder.cs`
