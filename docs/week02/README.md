# 2주차 — 프로젝트 준비 & 웹 빌드

> 컴퓨터그래픽스(2) · 2026학년도 2학기 · 최도현 교수  
> 작성자: 20201000 / 윤치혁  
> 최종 수정일: 2026-10-02

## 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 프로젝트명 | `WEB2D_20201000_PROJECT` |
| 개인 게임 주제 및 아트 | 선정 대기 |
| 장르 | 2D 탑뷰 서바이벌 액션 |
| 플랫폼 | Web (WebGL 2) |
| 조작 | WASD / 방향키 이동, 자동 공격 |
| 기본 샘플 | 원형 플레이어가 적을 피하면서 자동 공격으로 생존하는 게임 |

## 2. 개발 환경

Unity 6000.6.4f1 Apple Silicon + Web Build Support 설치 중.
Universal 2D / Universal RP / New Input System / TextMesh Pro를 사용한다.
수정된 PDF의 6000.6.x 안내를 따르며, 제공 README의 6000.5.1f1은 예시 버전으로 기록한다.

## 3. 프로젝트 초기 세팅

- [x] 제공 ZIP과 Starter Project v8 내용 확인
- [x] 원본 스크립트 및 `.meta` 복원 — 코드 변경 없음
- [x] 수업 제공 `.gitignore` 적용
- [ ] Unity 에디터 및 Web Build Support 설치
- [ ] `WEB2D_20201000_PROJECT` 이름으로 Universal 2D 템플릿 프로젝트 생성
- [ ] Unity에서 Starter 패키지 임포트 및 컴파일 확인
- [ ] Visible Meta Files / Force Text 확인
- [ ] `CG2 Starter → Step 1` 태그 등록
- [ ] `CG2 Starter → Step 2` 스프라이트 생성
- [ ] TMP Essential Resources 임포트
- [ ] `CG2 Starter → Step 3` 씬 구성 후 저장
- [ ] Play: WASD/방향키 이동, 자동 공격, 적 스폰 확인
- [ ] HP/EXP, 점수, 레벨, 생존 시간 표시 확인
- [ ] 게임 오버와 Restart 확인

### 씬 생성 절차

1. Universal 2D 템플릿으로 생성하고 패키지 임포트 및 컴파일을 기다린다.
2. 제공 `2주차_StarterProject_v8.unitypackage`를 임포트한다. 현재 저장소의 원본 파일을 사용할 경우에도 Unity의 정상 임포트/컴파일 확인이 필요하다.
3. `CG2 Starter` 메뉴의 Step 1, Step 2, Step 3을 순서대로 실행한다.
4. TMP 리소스가 필요하면 먼저 임포트한 뒤 Step 3을 실행한다.
5. `Assets/StarterProject/Scenes/SampleScene.unity`로 저장한다.

### 씬 구성 요약 — 제공 빌더 코드 기준

| 오브젝트 | 구성 / 역할 |
|---|---|
| Player | SpriteRenderer(Order 2), Rigidbody2D, CircleCollider2D, PlayerController, HitReceiver, Health, WeaponController |
| Enemy | SpriteRenderer(Order 1), Rigidbody2D, CircleCollider2D, EnemyAI, HitReceiver, Health |
| Projectile | SpriteRenderer(Order 3), Rigidbody2D, CircleCollider2D(Trigger), Projectile |
| Main Camera | Orthographic Size 7, 어두운 남색 배경, CameraFollow |
| Canvas | Screen Space - Overlay, HP/EXP Slider, TMP 점수·레벨·시간, GameOverPanel, RestartBtn, HUD |

렌더링 순서는 배경 → 적 → 플레이어 → 투사체 → Overlay UI이다.

## 4. 웹 빌드 확인

- [ ] Build Profiles에 Web 프로필 추가 및 활성화
- [ ] 현재 SampleScene을 빌드 씬에 포함
- [ ] Desktop Development 설정 확인
- [ ] `Builds/Web/`에 Build And Run 수행
- [ ] 브라우저에서 이동, 전투, 게임 오버, 재시작 확인

| 측정 항목 | 결과 |
|---|---|
| 빌드 소요 시간 | 미측정 |
| 브라우저 / 버전 | 미확인 |
| 정상 실행 여부 | 미검증 |
| 실행 캡처 | 미촬영 |

Editor Play는 개발 중 로직을 빠르게 확인하는 데, Web 빌드는 브라우저 환경과 성능을 확인하는 데 사용한다.
빌드 산출물은 Git 추적에서 제외한다. `index.html`을 직접 여는 대신 로컬 HTTP 서버로 실행한다.

## 5. PPU 32 vs Transform Scale 2

PDF 34쪽의 비교 문제. 아래는 **제공 코드로 계산한 예상 결과**이며 실측 결과가 아니다.
플레이어의 PNG는 64×64px, 초기 PPU는 64, Scale은 1이다. PDF의 128px 도식은 설명용 예시다.

| 조건 | PPU | Scale(X,Y) | 스프라이트 가로 크기 | 명시적으로 설정한 CircleCollider2D 반지름(월드) |
|---|---:|---|---:|---:|
| 기준 | 64 | (1,1) | 1 unit | 0.45 unit |
| A: PPU 변경 | 32 | (1,1) | 2 units | 0.45 unit |
| B: Scale 변경 | 64 | (2,2) | 2 units | 0.90 unit |

스프라이트 월드 크기 = 텍스처 픽셀 수 ÷ PPU × Transform Scale.
두 조건 모두 스프라이트는 두 배로 보이지만, PPU는 스프라이트 에셋의 크기를 바꾸며 Scale은 오브젝트의 콜라이더와 자식에도 영향을 준다. 같은 스프라이트를 사용하는 다른 오브젝트에도 PPU 변경이 적용된다.

### 비교 절차

1. 같은 해상도와 카메라 설정으로 기준 상태를 확인한다.
2. `spr_player.png`의 PPU를 32로 변경하고 Apply한다. Player Scale은 1로 유지한다.
3. Play 화면과 콜라이더를 확인하여 `screenshots/ppu32.png`로 캡처한다.
4. PPU를 64로 복원한 뒤 Player Scale을 (2,2,1)로 변경한다.
5. 같은 화면 조건에서 `screenshots/scale2.png`로 캡처한다.
6. 비교 기록 후 PPU 64 / Scale (1,1,1)로 복원한다.

- [ ] PPU 32 실제 실행 및 캡처
- [ ] Scale 2 실제 실행 및 캡처
- [ ] 실제 화면·충돌 범위 차이 관찰 기록
- [ ] 기본 설정 복원

실측 관찰: 아직 실행하지 않음.

## 6. GitHub 업로드 및 백업

- [x] `.gitignore`에 Library, Temp, Obj, Logs, UserSettings, 빌드 출력 제외 규칙 적용
- [x] 제공 스크립트 및 `.meta` 보존
- [ ] `Assets/`, `Packages/`, `ProjectSettings/` 포함 확인
- [x] 현재 추적 파일의 개별 크기 100MB 초과 없음 확인
- [x] 준비한 코드와 README GitHub 업로드 확인 (완성된 Unity 프로젝트 업로드는 대기)
- [ ] 완료된 2주차 프로젝트의 Assets / Packages / ProjectSettings를 ZIP으로 백업
- [ ] 4주차 재사용을 위한 완료 커밋/태그 기록

백업은 로컬 `Backups/`에 보관한다. 아직 Unity 프로젝트가 생성되지 않았으므로 완성본 백업은 만들지 않았다.

## 7. 트러블슈팅 기록

| 문제 | 확인 내용 / 대응 | 상태 |
|---|---|---|
| Unity 에디터 없음 | Unity Hub에서 6000.6.4f1 + Web 모듈 설치 시작 | 진행 중 |
| PDF/README 버전 차이 | 수정 PDF의 6000.6.x 기준 사용 | 방침 확정 |

## 8. 참고 자료

- 2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf, 6~14·23~35쪽
- 제공 `2주차 README.md`, `2주차 .gitignore`
- `Assets/StarterProject/README_StarterProject.md`
- `Assets/StarterProject/Scripts/Editor/StarterSceneBuilder.cs`
