[← 전체 주차 목차](../README.md)

# 3주차 — Batching과 Sprite Atlas

학번 **20201000** · 이름 **윤치혁** · 측정일 **2026-10-20 (KST)**  
기준: 「3주차 Batching과 Sprite Atlas(수정됨).pdf」 33쪽 및 제공 실습 ZIP.

## 실습 환경과 측정 방법

- Unity 6000.6.4f1, URP 17.6, Universal 2D, macOS / Apple M2 Pro / Metal 에디터 Play.
- Game View **Full HD 1920×1080**, **VSync OFF**, Stats ON, Gizmos OFF.
- 실습 씬: `Assets/DrawCallLab/DrawCallLab.unity`. 2주차 게임 씬과 분리했다.
- Random Seed 20260301, Spacing 0.8, Dynamic Batching OFF, Force Interleave OFF, 화면 오버레이 OFF.
- 제공 `DrawCallLab.cs`와 `DrawCallLabSceneBuilder.cs`는 원본 그대로 보존했다. 원본 로그의 실제 파이프라인 설정 되읽기와 머티리얼 개수를 확인했다.
- 수업 코드의 프레임 121 로그, Stats 화면, Frame Debugger를 함께 확인했다. 별도 에디터 도구 `Week03Recorder`는 워밍업 3초 후 프레임을 표본 수집하여 기록한다.
- 아래 FPS는 **표본 프레임 수 ÷ 표본 `unscaledDeltaTime` 합계**이며 합계가 5초 이상일 때 저장한다. 에디터 업데이트가 모든 렌더 프레임을 포착한다고 보장하지 않는 표본 평균이다. Stats의 Hardware FPS는 다른 시점의 순간값이므로 아래 평균과 일치하지 않는다.
- 텍스처 메모리는 수업 코드와 동일한 `width × height × 4` 합계, 1024로 나눈 **RGBA32 추정 KiB**이다. 표에서는 PDF 표기대로 KB로 썼다. 전체 앱 메모리나 GPU 전체 메모리 측정값이 아니다.
- 에디터·OS의 다른 작업 영향을 포함한 단일 환경 측정이다. 웹 빌드 성능으로 일반화하지 않는다. Frame Debugger는 성능 측정이 끝난 뒤 켰다.

[실측 CSV 전체](measurements.csv) · [수업 Console 로그 발췌](console-measurements.txt) · [PDF 항목별 대조](pdf-audit.md) · [원본 동일성 SHA-256](source-sha256.txt)

![Full HD 선택 및 VSync 미체크](screenshots/resolution-vsync.jpg)

## 1. 2주차 게임에서 드로우콜 확인 (PDF 6–9쪽)

| 조건 | 평균 Draw Calls | 평균 SetPass Calls | 측정 시각 |
|---|---:|---:|---|
| SRP ON | 6.83 | 6.00 | 22:22:07 |
| SRP OFF | 5.99 | 6.99 | 22:23:03 |

게임은 적·투사체·HUD가 시간에 따라 달라져 동일한 고정 프레임 비교가 아니다. 이 결과만으로 SRP의 효과를 단정할 수 없다. 이후 DrawCallLab에서 고정 개수와 랜덤 시드를 사용했다. 아래 Stats 캡처는 평균 구간보다 뒤의 프레임이므로 수치가 다르다.

[게임 SRP ON](screenshots/game-on.jpg) · [게임 SRP OFF](screenshots/game-off.jpg)

![게임 Frame Debugger — Draw Dynamic 확인](screenshots/game-frame-off.jpg)

## 2. 스프라이트와 측정 씬 준비 (PDF 10–13쪽)

| 폴더 | 텍스처 수 | 해상도 |
|---|---:|---|
| Characters | 64 | 64×64 |
| Enemies | 24 | 64×64 |
| Pickups (아이템) | 12 | 16×16 |
| Projectiles | 12 | 16×16 |
| 합계 | **112** | |

`spr_pig_down_idle0.png` Inspector에서 Sprite (2D and UI), Single, PPU 64, Full Rect, Point, Custom Pivot (0.5, 0.125)를 확인했다. 제공 메뉴 **CG2 Lab → 드로우콜 실습 씬 만들기**로 씬을 생성했다.

![예제 Sprite Inspector](screenshots/sprite-import.jpg)

## 3. Count 50 기본 비교 (PDF 14–20쪽)

Material Variants OFF, Atlas OFF. Single은 이름순 첫 스프라이트(16×16)를 사용한다.

| Mode | SRP | Draw Calls | SetPass | 참조 텍스처 | 추정 KB |
|---|---|---:|---:|---:|---:|
| Single | OFF | 2 | 2 | 1 | 1 |
| Random | OFF | 38 | 38 | 37 | 457 |
| Single | ON | 51 | 2 | 1 | 1 |
| Random | ON | 51 | 2 | 37 | 457 |

[Single OFF](screenshots/lab50-single-off.jpg) · [Random OFF](screenshots/50-random-off-no-atlas.jpg) · [Single ON](screenshots/50-single-on.jpg) · [Random ON](screenshots/50-random-on-no-atlas.jpg)

SRP는 실제 그리기 명령을 하나로 합치는 기능이 아니다. 50개 예제에서 Draw Calls는 51이지만 SetPass는 2로 줄었다. SRP OFF에서는 같은 텍스처를 사용하는 스프라이트가 묶여 37개 텍스처 + 최종 출력 1개가 됐다.

| Frame Debugger 항목 | SRP ON | SRP OFF |
|---|---|---|
| 렌더 트리 | RenderLoop.DrawSRPBatcher → SRP Batch | RenderLoop.Draw → Draw Dynamic |
| 스프라이트 이벤트 줄 | SRP Batch 1줄 | Draw Dynamic 37줄 |
| 실제 Draw Calls | SRP Batch Details에 50, 최종 출력 포함 51 | 37 + 최종 출력 1 = 38 |

![50개 SRP ON — Details의 Draw Calls 50](screenshots/frame-random50-on.jpg)
![50개 SRP OFF — Draw Dynamic 37개](screenshots/frame-random50-off.jpg)

## 4. MainAtlas 생성과 비교 (PDF 21–26쪽)

`Assets/Sprites/MainAtlas.spriteatlasv2`에 `Assets/Sprites` 폴더를 등록했다. V2 에셋 및 임포터에 PDF 설정을 저장하고 패킹 결과를 확인했다. 반복 설정 보조 도구는 `Week03Setup`이며, 제공 수업 스크립트는 변경하지 않았다.

| 설정 | 값 |
|---|---|
| Sprite Packer | Sprite Atlas V2 |
| Include in Build | ON |
| Allow Rotation / Tight Packing | OFF / OFF |
| Padding | 4 |
| Max Texture Size | 2048 |
| Filter Mode | Point |
| Compression | None (플랫폼 별도 override 없음) |
| Generate Mip Maps | OFF |
| 패킹 결과 | **112개, 1024×512, RGBA8, 2.0MB, 1페이지** |

![Atlas 설정과 패킹 미리보기](screenshots/atlas-settings-preview.jpg)

Count 50, Random, Material Variants OFF에서 재측정:

| SRP | Atlas | Draw Calls | SetPass | 텍스처 수 | 추정 KB |
|---|---|---:|---:|---:|---:|
| ON | OFF | 51 | 2 | 37 | 457 |
| ON | ON | 51 | 2 | 1 | 2048 |
| OFF | OFF | 38 | 38 | 37 | 457 |
| OFF | ON | 2 | 2 | 1 | 2048 |

[Atlas 적용 / SRP OFF](screenshots/50-random-off-atlas.jpg) · [Atlas 적용 / SRP ON](screenshots/50-random-on-atlas.jpg)

SRP OFF 기준 드로우콜은 **94.7% 감소**, 추정 메모리는 **약 4.48배 증가**했다. SRP ON에서는 Draw Calls와 SetPass가 그대로였다. Atlas의 전체 텍스처가 참조되므로 사용 중인 37개 이미지의 합계보다 메모리가 커질 수 있다.

**Window → Analysis → Sprite Atlas Analyzer**에서 실제 분석했다. 112 sprites, 2.0MB, 사용률 **35.0%**, 미사용 공간 **약 1.3MB**, 1페이지였다. 패킹 공간 낭비 항목이 표시됐고 다중 페이지·원본 압축 항목은 0이었다.

![Sprite Atlas Analyzer 결과](screenshots/atlas-analyzer.jpg)

## 5. 최종 성능 측정표 (PDF 30–31쪽)

학번 **20201000** · 이름 **윤치혁** · 2026-10-20 22:37–22:38 KST  
**Random / Count 5000 / Material Variants ON / VSync OFF**. 원본 로그에서 머티리얼 **5000개** 확인.

| 조건 | Draw Calls | SetPass | 텍스처 수 | 추정 텍스처 KB | 평균 FPS | 측정 시각 |
|---|---:|---:|---:|---:|---:|---|
| SRP ON · Atlas ✗ | 5001 | 12 | 112 | 1432 | **117.35** | 22:38:17 |
| SRP ON · Atlas ✓ | 5001 | 12 | 1 | 2048 | **149.37** | 22:37:12 |
| SRP OFF · Atlas ✗ | 5001 | 5001 | 112 | 1432 | **71.19** | 22:37:55 |
| SRP OFF · Atlas ✓ | 5001 | 5001 | 1 | 2048 | **60.54** | 22:37:31 |

별도로 캡처 시점의 Stats **Hardware FPS**도 남긴다. 평균과는 다른 시점/산정 방식의 수치다.

| 조건 | 캡처 시점 Hardware FPS |
|---|---:|
| SRP ON · Atlas ✗ | 142.0 |
| SRP ON · Atlas ✓ | 108.1 |
| SRP OFF · Atlas ✗ | 59.3 |
| SRP OFF · Atlas ✓ | 53.5 |

Atlas ON/OFF 순위는 순간값과 표본 평균에서 달라졌다. SRP ON의 이점은 두 방식 모두에서 보였지만, Atlas의 FPS 우열은 이번 단일 측정만으로 확정할 수 없다.

CSV에는 준비 단계의 반복 측정과 Frame Debugger 캡처를 위한 추가 실행도 그대로 남겨 두었다. 위 표는 최초 완료한 네 조합의 측정이며 가장 좋은 재측정만 선택한 표가 아니다.

![5000개 SRP ON Atlas OFF](screenshots/5000-on-no-atlas.jpg)
![5000개 SRP ON Atlas ON](screenshots/5000-on-atlas.jpg)
![5000개 SRP OFF Atlas OFF](screenshots/5000-off-no-atlas.jpg)
![5000개 SRP OFF Atlas ON](screenshots/5000-off-atlas.jpg)

## 6. 최종 Frame Debugger 관찰표 (PDF 32쪽)

동일한 5000개·Random·Material Variants ON, **Atlas OFF**에서 비교했다.

| 항목 | SRP ON | SRP OFF |
|---|---|---|
| 트리에 보이는 항목 | RenderLoop.DrawSRPBatcher → SRP Batch | RenderLoop.Draw → Draw Dynamic |
| 스프라이트 이벤트 줄 수 | **11줄** SRP Batch | **5000줄** Draw Dynamic |
| 최종 출력 포함 이벤트 수 | 12 | 5001 |
| 실제 Draw Calls | 5000 + 1 = **5001** | 5000 + 1 = **5001** |
| 선택한 첫 이벤트 Details | Draw Calls **454**, Vertices 1816 | Draw Calls **1**, Vertices 4 |

트리의 이벤트 수와 실제 Draw Calls는 구분해야 한다. ON은 여러 명령이 11개의 SRP Batch 이벤트에 묶여 표시되며, 첫 배치 하나만 해도 454개 명령이다. 50개 예제의 1줄과 달리 5000개에서는 여러 배치로 나뉘었다. `Draw Dynamic`이라는 이벤트 이름만 보고 URP Dynamic Batching 설정이 ON이라고 판단하지 않았다. 해당 설정은 OFF로 유지했다.

![제출 캡처 1 — SRP ON](screenshots/frame5000-on.jpg)
![제출 캡처 2 — SRP OFF](screenshots/frame5000-off.jpg)

## 7. 분석과 Atlas 그룹 설계 (PDF 27–28, 33쪽)

이번 5000개·개별 머티리얼 조건에서는 **SRP ON + Atlas ON**의 표본 평균 FPS가 가장 높았다. SRP ON은 SetPass를 5001→12로 낮췄지만 네 조건 모두 Draw Calls는 5001이었다. Atlas 단독 적용은 개별 머티리얼 비용을 없애지 못했으며 OFF 조건에서는 FPS도 개선되지 않았다. 따라서 “Atlas면 항상 빠르다” 또는 “SRP면 드로우콜이 줄어든다”로 결론 내리지 않는다.

현재 제출 씬은 SRP ON·Atlas ON으로 저장하되, Atlas가 항상 더 빠르다는 결론으로 해석하지 않는다. 실제 게임 전체 성능은 오브젝트 종류·렌더 순서·머티리얼·플랫폼이 달라지므로 별도 프로파일링이 필요하다.

수업의 그룹 설계 예시는 이후 게임 규모가 커질 때 적용한다. 항상 쓰는 플레이어·투사체·경험치는 Core_Gameplay, 스테이지 전용 적은 Enemy_Stage_01, 보스 전용 에셋은 Enemy_Bosses, 타일은 Environment_Tiles, UI는 UI_Common으로 나누면 등장 시점·셰이더·해제 시점을 맞출 수 있다. 이번 비교 실습은 PDF의 MainAtlas 1개를 유지했다.

## 다시 열고 확인하는 방법

1. Unity Hub → Add project from disk → 바탕화면 **WEB2D_20201000_PROJECT** 선택.
2. Unity에서 **CG2 Lab → 드로우콜 실습 씬 열기**.
3. 저장된 최종 조건은 Count 5000, Random, SRP ON, Material Variants ON, Atlas V2 ON이다. **Play**를 누르고 Game View의 Stats를 확인한다.
4. 비교하려면 Play를 끄고 Inspector에서 조건을 바꾼다. `Week03` 메뉴의 0–5번은 같은 조건을 빠르게 저장하는 보조 메뉴다.
5. Atlas 전환은 `CG2 Lab → Sprite Atlas 설정 열기 → Sprite Packer Mode`에서 Disabled / Sprite Atlas V2로 바꾸거나 `Week03 → 7 Atlas OFF / 8 Atlas ON`을 사용한다. Play를 끈 상태에서 전환한다.
6. CSV를 추가 기록하려면 **Week03 → Record next Play** 후 Play. 3초 워밍업 + 표본 누적 5초 후 1회 기록한다. 평소에는 자동 기록하지 않는다.
7. Frame Debugger는 **Window → Analysis → Frame Debugger → Enable**. 확인 후 Disable하고 Play를 종료한다.
8. 기존 게임은 `Assets/StarterProject/Scenes/SampleScene.unity`에서 연다. 2주차 소스와 결과 기록은 그대로 보존했다.

3주차는 에디터의 배칭/Atlas 분석 과제이다. 제출 결과는 이 README·소스·실측 CSV·캡처이며, 웹 FPS 측정을 했다고 주장하지 않는다.

## 이 주차 완료 시점의 프로젝트

[주차 완료 코드 보기](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/tree/47155c1) · [변경 기록](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/commit/47155c1)

이 폴더에는 해당 주차의 실습 기록·측정값·스크린샷을 보관한다. 최신 누적 Unity 프로젝트는 저장소 루트에서 실행한다.
