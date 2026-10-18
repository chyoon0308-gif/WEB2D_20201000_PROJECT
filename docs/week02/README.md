# 2주차 — 프로젝트 준비 & 웹 빌드

> 컴퓨터그래픽스(2) | 2026학년도 2학기 | 담당교수: 최도현
>
> 작성자: 20201000 / 윤치혁 · 최종 확인일: 2026-10-18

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

### 에디터 검증

2026-10-18에 동일한 소스 복사본의 실제 Game View / Play Mode에서 확인했다. 자동 검증 도구는 제출 게임 코드에 포함하지 않았다.

- D 및 위쪽 방향키 입력에 따른 플레이어 이동
- 적 생성 및 자동 전투 후 점수 증가
- 점수 HUD 갱신
- 체력 0 → 게임 오버 및 시간 정지, 게임 오버 패널 표시
- Restart 버튼 이벤트 → 씬 재시작, 점수 0 및 HP 100 복원

[검증 로그](editor-validation.txt). 화면 없는 배치 모드는 입력 전달 문제로 실패했으며, 실제 Game View에서 다시 실행한 최종 검증은 모두 통과했다.

## 4. 웹 빌드 확인

- [x] SampleScene을 포함한 Web 빌드 생성
- [x] Development Build / Compression Disabled 설정
- [x] 로컬 HTTP 서버에서 브라우저 실행
- [x] 자동 공격·점수 증가·게임 오버·Restart 재확인

| 항목 | 결과 |
|---|---|
| 최초 빌드 시간 | 기존 실습 기록의 BuildReport: 236.3초 |
| 주요 산출물 | Web.wasm 96,512,977 bytes, Web.data 14,760,217 bytes |
| 최종 재확인 | 2026-10-18, Codex 내장 브라우저, `http://127.0.0.1:8765/` |
| 게임 오버 결과 | Score 20, 생존 시간 15.9초 |
| Restart | 점수·시간 초기화 및 HP 복원 확인 |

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

## 6. 실행 방법

1. Unity Hub에서 프로젝트 폴더를 추가하고 Unity 6000.6.4f1로 연다.
2. 패키지 임포트가 끝나면 `Assets/StarterProject/Scenes/SampleScene.unity`를 연다.
3. Play를 실행한다.
4. 웹 테스트: `File → Build Profiles → Web → Build And Run`.
5. 기존 빌드가 있으면 `python3 -m http.server 8765 --directory Builds/Web`로 실행한다.

## 7. GitHub 업로드 및 백업

- [x] `.gitignore`: Library / Temp / Obj / Logs / UserSettings / 빌드 출력 제외
- [x] Assets / Packages / ProjectSettings 및 `.meta` 포함
- [x] 제출 파일 중 100MB 초과 없음 확인
- [x] Assets / Packages / ProjectSettings ZIP 백업 및 무결성 검사
- [x] 원본 게임 스크립트 보존 확인

최종 제출은 `week02` 태그로 보존한다. [백업 ZIP 및 릴리스](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/releases/tag/week02)에서 4주차 재사용용 프로젝트를 받을 수 있다.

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
