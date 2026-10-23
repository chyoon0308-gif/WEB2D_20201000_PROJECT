[← 전체 주차 목차](../README.md)

# 2주차 — 프로젝트 준비 & 웹 빌드

> 컴퓨터그래픽스(2) | 2026학년도 2학기 | 담당교수: 최도현
>
> 작성자: 20201000 / 윤치혁 · 최종 확인일: 2026-10-20

## 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 프로젝트명 | WEB2D_20201000_PROJECT |
| 장르 | 2D 탑뷰 자동 전투 생존 게임 |
| 플랫폼 | Web (WebGL 2) |
| 조작 | WASD / 방향키 이동, 가까운 적 자동 공격 |
| 개인 기획명 | 네온 아레나 |
| 개인 주제·아트 선정 | 도형 기반 생존 게임, 파랑·빨강·노랑의 미니멀 아트 |

**구현 기준은 2주차 PDF와 제공 StarterProject v8이다.** 개인 기획명은 PDF의 주제·아트 선정 항목에만 해당한다. 게임 스크립트·씬 빌더·기본 도형과 색상은 수업 샘플을 유지했으며, 임의 기능이나 별도 아트는 추가하지 않았다.

## 2. 개발 환경

| 항목 | 값 |
|---|---|
| Unity | 6000.6.4f1 (Apple Silicon) |
| 템플릿 / 렌더링 | Universal 2D / URP 17.6.0, 2D Renderer |
| 입력 | New Input System 1.20.0 |
| UI | uGUI 2.6.0 / TextMesh Pro Essential Resources |
| 웹 빌드 | WebGL 2, Development Build, Compression Disabled |

PDF는 6000.6.x, 제공 README 예시는 6000.5.1f1로 달라 수정된 PDF의 버전을 기준으로 사용했다.

## 3. 프로젝트 초기 세팅

- [x] Universal 2D 프로젝트 준비, StarterProject v8 코드와 `.meta` 임포트
- [x] Visible Meta Files / Force Text 확인
- [x] Step 1: Player / Enemy / Projectile 태그 등록
- [x] Step 2: 스프라이트 생성, PPU 64 적용
- [x] TMP Essential Resources 임포트
- [x] Step 3: 프리팹·오브젝트·컴포넌트·UI 생성
- [x] `Assets/StarterProject/Scenes/SampleScene.unity` 저장 및 빌드 씬 등록
- [x] Unity Editor Play Mode에서 이동·자동 공격·적 생성·HUD·게임 오버·재시작 확인

### 씬 구성

| 오브젝트 | 주요 구성 |
|---|---|
| Player | SpriteRenderer(Order 2), Rigidbody2D, CircleCollider2D(r=0.45), PlayerController, HitReceiver, Health, WeaponController |
| Enemy | SpriteRenderer(Order 1), Rigidbody2D, CircleCollider2D(r=0.4), EnemyAI, HitReceiver, Health |
| Projectile | SpriteRenderer(Order 3), Rigidbody2D, CircleCollider2D(Trigger), Projectile |
| Main Camera | Orthographic Size 7, 남색 배경, CameraFollow |
| Canvas | Screen Space - Overlay, HP/EXP Slider, TMP 점수·레벨·시간, GameOverPanel, RestartBtn, HUD |

화면 순서: 배경 → 적(1) → 플레이어(2) → 투사체(3) → Overlay UI.

Inspector 직접 확인 결과와 오브젝트별 캡처: [컴포넌트 검토](component-review.md).

### 에디터 검증

2026-10-18에 동일한 소스 복사본의 실제 Game View / Play Mode에서 확인했다. 자동 검증 도구는 제출 게임 코드에 포함하지 않았다.

- D 및 위쪽 방향키 입력에 따른 플레이어 이동
- 적 생성 및 자동 전투 후 점수 증가
- 점수 HUD 갱신
- 체력 0 → 게임 오버 및 시간 정지, 게임 오버 패널 표시
- Restart 버튼 이벤트 → 씬 재시작, 점수 0 및 HP 100 복원

[검증 로그](editor-validation.txt). 화면 없는 배치 모드는 입력 전달 문제로 실패했으며, 실제 Game View에서 다시 실행한 최종 검증은 모두 통과했다.

### 2026-10-20 에디터 추가 실행

바탕화면 `WEB2D_20201000_PROJECT`의 저장된 Starter 씬을 Unity 에디터에서 열고 Play를 실행했다. D/W 입력 후 Scene View의 플레이어와 카메라 위치 변화를 확인했다. 적 생성, 자동 공격, HP 감소와 EXP/레벨 상승을 확인했으며 **Score 30, Lv.2, 생존 19.3초**에 게임 오버가 표시됐다.

| 에디터 Play | 에디터 게임 오버 |
|---|---|
| ![Editor Play](screenshots/week02-editor-play.png) | ![Editor game over](screenshots/week02-editor-gameover.png) |

## 4. 웹 빌드 확인

- [x] File → Build Profiles → Add Build Profile → Web → Desktop - Development 생성 및 Active 확인
- [x] Scene List에서 StarterProject/Scenes/SampleScene 활성화 확인
- [x] Build Profiles의 Build And Run 실행 및 Chrome 자동 열림 확인
- [x] SampleScene을 포함한 Web 빌드 생성
- [x] Development Build / Compression Disabled 설정
- [x] 로컬 HTTP 서버에서 브라우저 실행
- [x] VS Code Live Server에서 기존 빌드 실행(PDF 31쪽), [실행 캡처](screenshots/week02-live-server.png)
- [x] 자동 공격·점수 증가·게임 오버·Restart 재확인

| 항목 | 결과 |
|---|---|
| 최초 빌드 시간 | 기존 실습 기록의 BuildReport: 236.3초 |
| 주요 산출물 | Web.wasm 96,512,977 bytes, Web.data 14,760,217 bytes |
| 최종 빌드/실행 | 2026-10-20, Build And Run → Chrome `http://localhost:64075/` |
| 이번 빌드 시간 | 129.741초, Succeeded (Unity 에디터 로그) |
| 이번 산출물 경로 | `BuildWebWeek02/` (Git 제외) |
| 게임 오버 결과 | Score 20, 생존 시간 14.7초 |
| Restart | 점수·시간 초기화 및 HP 복원 확인 |

[이번 빌드 검증 기록](build-validation-20261020.txt).

| Web 프로필 | 빌드 씬 목록 |
|---|---|
| ![Web profile](screenshots/week02-build-profile.png) | ![Scene List](screenshots/week02-build-scenes.png) |

| 웹 게임 오버 | Restart 후 점수·HP 초기화 |
|---|---|
| ![Web game over](screenshots/week02-web-gameover.png) | ![Restart](screenshots/week02-web-restart.png) |

Editor Play는 로직을 빠르게 확인하고, Web 빌드는 브라우저 실행 환경을 확인한다. 웹 산출물은 `.gitignore`로 제외한다. `index.html`은 `file://`로 직접 여는 대신 HTTP 서버를 사용한다.

## 5. PPU 32와 Transform Scale 2 비교

PDF 34쪽 문제를 따라, 플레이어 PNG(64×64px), Orthographic Size 7, 1280×720 기준으로 비교했다. PDF의 128px 도식은 설명 예시이며 제공 빌더의 플레이어는 64px이다.

| 기준: PPU 64 / Scale 1 | A: PPU 32 / Scale 1 | B: PPU 64 / Scale 2 |
|---|---|---|
| ![기준](screenshots/baseline.png) | ![PPU32](screenshots/ppu32.png) | ![Scale2](screenshots/scale2.png) |

초록 원은 콜라이더 범위를 나타내는 비교용 표시다. 오른쪽 빨간 원은 크기를 바꾸지 않은 적이다. 비교용 표시와 적 배치는 저장된 게임 씬에 추가하지 않았다.

| 조건 | 스프라이트 폭 | 콜라이더 반지름 | 계산한 화면 폭 |
|---|---:|---:|---:|
| 기준 | 1.00 unit | 0.45 unit | 51.4px |
| PPU 32 | 2.00 unit | 0.45 unit | 102.9px |
| Scale 2 | 2.00 unit | 0.90 unit | 102.9px |

스프라이트 폭 = 원본 픽셀 ÷ PPU × Scale. 두 조건 모두 그림은 두 배로 커진다. PPU 변경은 스프라이트 에셋의 크기를 바꾸므로 명시적으로 설정된 콜라이더 반지름은 그대로다. Transform Scale 변경은 오브젝트의 콜라이더와 자식에도 적용된다. PPU 변경은 같은 에셋을 사용하는 다른 오브젝트에도 영향을 준다.

화면 폭은 월드 폭 × 720 ÷ (7 × 2)로 계산했다. [Unity 측정 로그](ppu-measurements.txt).

- [x] PPU 32 적용 후 Unity 카메라 렌더 캡처
- [x] PPU 64로 복원 후 Scale 2 렌더 캡처
- [x] 화면 크기·충돌 범위 차이 설명
- [x] 최종 PPU 64 / Scale 1 복원

캡처는 `Assets/Editor/Week02Tasks.cs`의 `CapturePpuComparison()`으로 생성했다. 수업 빌더의 게임 코드에는 수정이 없다.

### PDF 34쪽 실제 Play 비교 (2026-10-20 추가 완료)

Unity Inspector에서 스프라이트의 PPU를 32로 변경·Apply하고 Play를 실행했다. 7초 시점에 일시 정지해 게임 화면과 PPU 값을 함께 캡처했다. Play를 종료하고 PPU를 64로 복원·Apply한 다음 Player의 Transform Scale X/Y/Z를 2로 바꾸고 다시 Play를 실행했다. 6초 시점의 게임 화면과 Scale 값을 함께 캡처했다. 두 실행에서 같은 Game View 크기와 카메라 설정을 유지했다. 화면 상단의 Game View 확대율 2x는 양쪽에 동일하게 적용되어 있으며 Transform Scale과 별개다.

| PPU 32 / Scale 1 — 실제 Play 7초 | PPU 64 / Scale 2 — 실제 Play 6초 |
|---|---|
| ![PPU 32 실제 Play](screenshots/ppu32-play-inspector.jpg) | ![Scale 2 실제 Play](screenshots/scale2-play.jpg) |

두 조건에서 파란 원의 화면 크기는 같게 커졌다. 적의 위치는 매번 무작위로 생성되므로 서로 다르다. 콜라이더 반지름 속성은 0.45로 같지만 Scale 2에서는 월드 반지름이 0.90이 된다. 위의 카메라 렌더 비교는 이 차이를 초록 선으로 설명하는 보조 자료다.

- [x] PPU 32 조건 실제 Play 캡처
- [x] PPU 64 / Scale 2 조건 실제 Play 캡처
- [x] 두 결과 비교와 차이 설명
- [x] PPU 64 / Scale (1,1,1) 복원 및 저장

[복원된 Player](screenshots/restored-player.jpg). 저장 후 Git 비교에서 씬·스프라이트 메타·수업 게임 스크립트 변경이 없음을 확인했다.

## 6. 실행 방법

1. Unity Hub에서 프로젝트 폴더를 추가하고 Unity 6000.6.4f1로 연다.
2. 패키지 임포트가 끝나면 `Assets/StarterProject/Scenes/SampleScene.unity`를 연다.
3. Play를 실행한다.
4. 웹 테스트: `File → Build Profiles → Web - Desktop - Development → Build And Run`.
5. 기존 빌드 실행(PDF 31쪽): VS Code에서 프로젝트 루트를 열고 `BuildWebWeek02/index.html`을 선택한 뒤 **Live Server: Open with Live Server**를 실행한다. 이번 확인 주소는 `http://127.0.0.1:5500/BuildWebWeek02/index.html`이다.

## 7. GitHub 업로드 및 백업

- [x] `.gitignore`: Library / Temp / Obj / Logs / UserSettings / 빌드 출력 제외
- [x] Assets / Packages / ProjectSettings 및 `.meta` 포함
- [x] 제출 파일 중 100MB 초과 없음 확인
- [x] Assets / Packages / ProjectSettings ZIP 백업 및 무결성 검사
- [x] 원본 게임 스크립트 보존 확인

10월 18일 제출은 `week02` 태그로 보존한다. 10월 20일 추가 검증은 별도 커밋으로 기록하며 기존 태그를 덮어쓰지 않는다. [백업 ZIP 및 릴리스](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/releases/tag/week02)에서 4주차 재사용용 프로젝트를 받을 수 있다.

추가 백업: `Backups/WEB2D_20201000_week02_20261020.zip` (Assets / Packages / ProjectSettings 전체, ZIP 무결성 통과). [SHA-256](backup-20261020.sha256).

## 8. 트러블슈팅

| 문제 | 대응 |
|---|---|
| TMP 폰트가 비어 있음 | Essential Resources 복원 후 씬 빌더 재실행 |
| HUD 텍스트의 중앙 앵커 | 제공 빌더의 설정을 그대로 유지 |
| iCloud 파일 읽기 지연 | 원본을 보존하고 로컬 복사본에서 검증 및 제출 작업 수행 |
| 배치 모드 키 입력 미전달 | 실제 Game View / Play Mode에서 재검증 |
| PDF와 README 버전 차이 | 수정 PDF의 6000.6.x 기준 적용 |

## 9. 참고 자료

- 2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf
- 2주차 실습 파일 (1).zip의 README, `.gitignore`, StarterProject v8

## 10. 원문 대조 및 최종 보완

- [x] PDF 35쪽 전체 대조 및 제공 README 양식 확인: [쪽별 대조표](pdf-audit.md)
- [x] PDF 18–21쪽 Inspector 직접 확인 및 캡처: [컴포넌트 검토](component-review.md)
- [x] PDF 31쪽 VS Code Live Server 실제 실행
- [x] PDF 34쪽 PPU32/Scale2 각각의 실제 Play 실행 화면 캡처와 기본값 복원

이전 기록에 남아 있던 두 실습 항목을 완료했다. 과거 최초 생성/커밋의 클릭 순서를 소급해서 증명한다는 의미는 아니다.

### 오류 해결

Unity 메인 창 좌표 선택 실패는 창 메뉴와 Hierarchy 검색을 통해 포커스를 다시 잡은 뒤 해소되었다. 이후 실제 오브젝트 선택, Inspector 편집, Play 실행 및 캡처가 가능했다. 도구 오류의 내부 원인까지 확정한 것은 아니다.

재시작 시 Packages with Errors는 `com.unity.purchasing` 4.15.0의 지원 종료 경고였다. [실제 경고 화면](screenshots/week02-package-warning.jpg). 수업 코드에서 이 패키지를 참조하지 않는 것을 검색으로 확인한 뒤 프로젝트 의존성에서 제거했다. Unity가 잠금 파일을 갱신했고 컴파일 및 두 번의 Play 실행이 성공했다. 수업 게임 스크립트는 수정하지 않았다.

최종 Web Build And Run도 **46.867초, Succeeded**로 성공했다. Chrome 자동 실행 주소는 `http://localhost:65177/`이며 [검증 기록](final-validation-20261020.txt)에 남겼다.

최종 패키지 설정을 포함한 4주차 재사용용 백업: `Backups/WEB2D_20201000_week02_final_20261020.zip` (Assets/Packages/ProjectSettings, ZIP 무결성 검사 통과). [SHA-256](backup-final-20261020.sha256). 이전 백업은 보존했다.

최종 웹 실행: Score 30, Lv.2, 생존 17.0초 후 게임 오버 확인.

![최종 Web 실행](screenshots/week02-final-web.jpg)

## 이 주차 완료 시점의 프로젝트

[주차 완료 코드 보기](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/tree/7c4002c) · [변경 기록](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/commit/7c4002c)

이 폴더에는 해당 주차의 실습 기록·측정값·스크린샷을 보관한다. 최신 누적 Unity 프로젝트는 저장소 루트에서 실행한다.
