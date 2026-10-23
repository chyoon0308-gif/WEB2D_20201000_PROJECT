[← 전체 주차 목차](../README.md)

# 4주차 — Tilemap 렌더링 최적화

학번 **20201000** · 이름 **윤치혁** · 측정일 **2026-10-20 (KST)**

수정된 PDF 27쪽과 제공 패키지 2개를 기준으로 준비 → 5개 기본 조건 → Atlas 추가 조건 → 게임 적용 순서로 실행했다. [PDF 전체 대조표](pdf-audit.md), [Console 실측 원문](measurements.txt), [준비·게임 검증 로그](verification.txt).

## 환경과 공통 조건

Unity 6000.6.4f1 / Apple M2 Pro / Metal / URP 17.6 / Web 대상의 **Editor Play 측정**이다. Web 브라우저 빌드 성능과 같다고 해석하지 않는다.

- Game view: **Full HD 1920×1080**; Orthographic Size **7** (세로 14, 가로 약 24.8889유닛).
- PPU **64**; 타일 **32×32px** → **0.5×0.5유닛**; Grid **(0.5, 0.5, 0)**.
- Random Seed **20260401**; Show Overlay **OFF**; VSync **OFF**.
- SRP Batcher 설정 ON, Dynamic Batching OFF. 타일맵 Draw 이벤트는 Frame Debugger에서 SRP Batcher 비호환으로 표시된다. 타일맵의 병합을 SRP Batcher 효과라고 해석하지 않는다.
- 매 조건 **Stop → 설정 변경 → Play → 2초 이상 대기**. 수업 코드가 121번째 LateUpdate에 출력한 수치를 표에 사용했다. FPS는 코드의 이동 평활값이며 장시간 평균이 아니다. Stats 캡처는 그보다 나중 시점이라 FPS가 다르다.
- #1~#5 측정 당시 타일용 Atlas는 없었다. #6에서 4개 시트를 TileAtlas에 넣었다. 재현 메뉴는 #1~#5에서 Atlas를 끄고 #6에서 켠다.

## 준비 결과

1. Starter v8 재임포트 확인: Unity가 **모든 에셋이 이미 존재함**을 표시했다. [화면](screenshots/starter-present.jpg).
2. 4주차 코드·아트 패키지 2개 임포트. 제공 C# 파일 **9개 모두 원본과 바이트 단위 동일**하다.
3. PPU 통일 메뉴 실행: 기존 120장 모두 이미 64여서 변경 0장. 제공 코드가 변경 없음으로 종료하므로 `ppu_backup.json`은 생성되지 않았다.
4. Sorting Layer: **Ground → Wall → Default → Entity → FX**. 플레이어·적은 Entity, 투사체는 FX. 기존 씬과 프리팹을 이동하고 Global Light 2D 대상 레이어를 복구·진단했다.
5. 생성 결과: PNG **4장**, 스프라이트 **48장**, 일반 Tile **32개**, 벽 RuleTile **1개 / 규칙 16개**.
6. `tile_ground_32.png` Inspector에서 **Multiple / Full Rect / PPU 64 / Clamp / Point / RGBA32 비압축** 확인. [Inspector](screenshots/texture.jpg).
7. 벽 연결 검증: 66칸 패턴, **이웃 마스크 16/16**. 선택 해제 후 직선·모서리·T자·십자·방·단독 타일 연결 확인. 검증 패턴은 확인 후 삭제했다. [Scene 화면](screenshots/rule-connections.jpg).

## 성능 측정 기록표

| # | 맵 | 렌더 모드 | 텍스처 | 청크컬링 | DrawCalls | SetPass | Tris | FPS (Console) |
|---|---|---|---|---|---:|---:|---:|---:|
| 1 | 80×80 | Chunk | Single (1종) | Auto | 2 | 5 | 8,193 | 939.9 |
| 2 | 80×80 | Individual | Single (1종) | Auto | 1,401 | 10 | 2,801 | 476.1 |
| 3 | 80×80 | Chunk | Mixed (4종) | Auto | 5 | 5 | 8,193 | 1,091.3 |
| 4 | 80×80 | Chunk | Single (1종) | Manual (4,4,4) | 2 | 5 | 10,241 | 841.2 |
| 5 | 50×50 | SpriteRenderer | Single (1종) | 해당 없음 | 1,451 | 7 | 2,901 | 386.1 |
| 6 | 80×80 | Chunk | Mixed+Atlas (1종) | Auto | 2 | 5 | 8,193 | 1,189.3 |

#1 최초 실행은 968.4 FPS였고 화면 캡처를 다시 확보한 두 번째 실행의 939.9 FPS를 표에 사용했다. 두 실행 모두 원문에 보존했다. #5의 옵션 Auto는 켜져 있으나 SpriteRenderer에는 청크 컬링이 적용되지 않는다. 측정 후 Use Sprite Renderers Instead를 OFF, 맵 크기를 80으로 복원했다.

### 제출용 Stats 캡처

PDF 25쪽은 3장, 26쪽은 “2장(#1,#2,#6)”으로 표기가 엇갈린다. 명시된 **세 조건 모두** 첨부했다.

**#1 Chunk / Single / Auto**

![조건 1](screenshots/case-01.jpg)

**#2 Individual / Single / Auto**

![조건 2](screenshots/case-02.jpg)

**#6 Chunk / Mixed+Atlas / Auto**

![조건 6](screenshots/case-06.jpg)

추가 캡처: [#3 Mixed](screenshots/case-03.jpg), [#4 Manual](screenshots/case-04.jpg), [#5 SpriteRenderer](screenshots/case-05.jpg), [TileAtlas 설정·256×256 패킹](screenshots/atlas.jpg).

## 추가 분석

### 삼각형과 컬링

전체 6,400타일을 그리면 타일 geometry는 12,800 tris이다. #1·#6의 전체 프레임 8,193 tris에는 최종 출력의 삼각형 1개가 포함된다. 실제 Frame Debugger #6에서 **TilemapRenderer Draw Dynamic: 정점 16,384 / 인덱스 24,576 / Draw 1회**, **BlitFinalToBackBuffer: 정점 3 / Draw 1회**를 확인했다. 따라서 타일은 `24,576÷3=8,192 tris`, `8,192÷2=4,096타일`로 32×32 청크 4개분이다. 전체보다 2,304타일이 적다. PDF의 8,192와 이번 전체 프레임 8,193의 차이는 이 출력 삼각형이다.

[타일 Draw](screenshots/tile-draw.jpg) · [최종 출력 Draw](screenshots/final-blit.jpg)

#2는 `(2,801−1)÷2=1,400타일`로 더 정밀하게 컬링한다. 하지만 전체 드로우콜은 2→1,401(700.5배), SetPass는 5→10으로 늘고 이번 FPS도 감소했다. 적은 삼각형만으로 빠르다고 판단할 수 없다.

#4는 `(10,241−1)÷2=5,120타일`, 즉 32×32 청크 5개분이다. Auto의 4,096타일보다 **25% 더 처리**하면서 DrawCalls는 2로 같다. 필요한 이유 없이 컬링 경계를 키우지 않는다.

### Mixed와 Atlas

#3은 4개 텍스처 때문에 DrawCalls가 5로 증가했다. #6은 동일 Seed/맵/Chunk/Auto에서 4시트를 **하나의 256×256 Atlas**로 묶어 참조 텍스처 1종, DrawCalls 2가 됐다. 전체 드로우콜 **60% 감소**, 타일 Draw만 보면 **4회→1회(75% 감소)**다. Tris 8,193 및 SetPass 5는 그대로다. 텍스처 통합이 geometry를 줄이는 작업이 아니라는 뜻이다.

이번 Console FPS는 1,091.3→1,189.3이지만 단일 짧은 실행이라 일반적인 개선율로 단정하지 않는다. #3이 #1보다 높은 것처럼 측정 시점·에디터 부하에 따른 변동도 있다. 확실한 변화는 텍스처 수와 드로우콜 감소다.

### SpriteRenderer 및 실제 게임 선택

#5는 전체 객체가 2,500개로 줄어도 DrawCalls 1,451, SetPass 7이다. `(2,901−1)÷2=1,450`개의 보이는 스프라이트 외에 GameObject/Renderer 관리 비용이 있다. 정적인 바닥·벽은 Chunk를 사용하고, 캐릭터와 개별 앞뒤 정렬이 필요한 오브젝트만 별도 Tilemap의 Individual로 분리한다.

SRP Batcher는 호환 렌더러의 CPU 상태 처리, Atlas는 텍스처 전환, Chunk는 타일 그룹화·드로우콜을 각각 다룬다. 이번 타일 Draw는 SRP 비호환 표시였으므로 설정 ON 자체를 배칭의 근거로 삼지 않았다. 맵을 키워도 카메라 범위와 컬링이 같으면 렌더링량은 비슷할 수 있지만 생성·메모리·물리 비용까지 같다는 뜻은 아니다.

## 실제 게임 적용과 검증

실제 2주차 씬 위치는 `Assets/StarterProject/Scenes/SampleScene.unity`이다. PDF의 예시 위치 `Assets/Scenes/SampleScene.unity` 대신 기존 실제 씬에 적용했다.

- 제공 메뉴로 **60×60 / 바닥 3,600칸 / 벽 549칸 / 월드 ±15** 생성.
- Ground·Wall Tilemap 모두 Chunk. 벽은 TilemapCollider2D + Static Rigidbody2D + CompositeCollider2D, **경로 10개**로 병합.
- 제공 패키지에는 설명에 언급된 Cinemachine 카메라 리그가 없어 생성 로그가 “경계 없음(건너뜀)”이었다. 기존 CameraFollow를 유지하면서 별도 `Week04CameraBounds.cs`를 Main Camera에 추가했다. Ground의 셀 경계와 실제 카메라 화면 크기를 이용해 추적 후 위치를 제한한다.
- 정상 게임 Play에서 WASD를 각각 3.5초간 눌러 검사했다. 적·공격·플레이어 컨트롤러를 끄거나 좌표를 강제 이동하지 않았다.

| 입력 | 실제 플레이어 (x,y) | 실제 카메라 (x,y) | 벽 접촉 | 관찰 |
|---|---|---|---|---|
| D | (13.5450,0) | (2.5556,0) | True | 오른쪽 외벽에서 정지 |
| A | (-7.0450,0) | (-2.5556,0) | True | 왼쪽 내부 기둥에 막힘; 카메라는 왼쪽 한계에 도달 |
| W | (0,13.5450) | (0,8) | True | 위쪽 외벽에서 정지 |
| S | (0,-13.5450) | (0,-8) | True | 아래쪽 외벽에서 정지 |

가로 카메라 한계는 `15−7×(1920/1080)=2.5556`, 세로는 `15−7=8`로 실측과 일치한다. 캐릭터와 투사체가 바닥·벽보다 위에 표시되는 것도 확인했다.

[오른쪽](screenshots/right.jpg) · [왼쪽](screenshots/left.jpg) · [위쪽](screenshots/up.jpg) · [아래쪽](screenshots/down.jpg)

![아래쪽 외벽 충돌과 카메라 정지](screenshots/down.jpg)

## 열어서 확인하기

1. Unity Hub에서 바탕화면 **WEB2D_20201000_PROJECT**를 연다.
2. 게임: **Week04 → Open game scene**, Play. WASD/방향키로 이동한다.
3. 실습: **CG2 Lab → 4주차 준비 → 5. 타일맵 실습 씬 열기**. 저장된 마지막 상태는 #6이다.
4. 조건을 바꾸려면 Stop 후 **Week04 → 1~6** 메뉴를 선택하고 Play. Game view는 Full HD, Stats ON으로 유지한다. #1~#5 메뉴는 Atlas를 끄므로 최종에는 #6을 선택해 다시 켠다.
5. `Week04/Log game state`는 현재 플레이어·카메라 좌표와 실제 Collider 접촉 여부만 기록한다.

4주차 PDF에는 새 Web 빌드 제출 단계가 없으므로 이번 성능표는 Editor 결과이다. 이전 주차 결과는 Git 이력 및 해당 주차 문서에 보존했다.

## 이 주차 완료 시점의 프로젝트

[주차 완료 코드 보기](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/tree/0cb932d) · [변경 기록](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/commit/0cb932d)

이 폴더에는 해당 주차의 실습 기록·측정값·스크린샷을 보관한다. 최신 누적 Unity 프로젝트는 저장소 루트에서 실행한다.
