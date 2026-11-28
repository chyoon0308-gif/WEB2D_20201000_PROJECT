# 8주차 — 2D 라이트와 그림자

[← 주차별 목록](../README.md) · [PDF 대조표](pdf-audit.md) · [체크포인트](measurements/checkpoint.txt)

**20201000 윤치혁 · 2026-11-28 · Unity 6000.6.4f1 / URP 17.6 / Metal / Apple M2 Pro**  
Game 뷰 **Full HD (1920×1080) · Play Focused**, Color Space **Linear**, 2D Renderer Light Render Scale **0.5**.

## 요약 3줄

1. 7주차 화면은 바닥 반사율 **2.8%**라 명암 폭이 **8**칸뿐이었다 — 그림은 밝게(바닥 48.1% · 벽 36.7%), 어둠은 낮은 환경광(0.06 · 푸른빛)으로 만들자 횃불 · 가로등을 켠 화면의 명암 폭이 **128**이 됐다.
2. 벽에 Shadow Caster 2D를 붙여도 Casting Source가 **TilemapCollider2D(도형 0개)**면 오류 없이 그림자가 없다 — **CompositeCollider2D(도형 28개)**로 바꾸고 조명 Shadows · Strength 1을 켜자 그늘 면적 **0.0% → 6.6%** · 깊이 58%, 그림자는 빛의 정반대(178~180°)로 뻗었다.
3. 그림자 조명 하나는 일반 조명보다 비싸다 — 일반 조명 DrawCalls +2 · SetPass +2 · 메모리 0, 그림자 조명 **DrawCalls +8 · SetPass +20 · 렌더 텍스처 +2장 · +3.95 MB**. 그림자는 효과가 큰 조명에만 켠다.

## PDF 제출 기록표 — 측정 #1 · #3 · #4 · #6

학번 **20201000** · 이름 **윤치혁** · 측정 일시 **2026-11-28 15:03~15:14 KST** · Game 뷰 **1920×1080**

### 측정 #1 — 7주차 화면 (Console 원문)

```text
[측정] #1 7주차 화면 — 고정 카메라 · 캐릭터 숨김 · 게임 정지
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| 7주차 밤 장면 | 7 | 10 | 15 | **8** | 0.0% |
| 그림 | 평균 반사율 |
|---|---|
| 바닥 tile_ground_32 | **2.8%** |
| 벽 tile_wall_32 | **8.6%** |
```

### 측정 #3 — 조명 전후 (Console 원문)

```text
[측정] #3 조명 전후 — 고정 카메라 · 캐릭터 숨김 · 그림자 끔
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| ⓐ 7주차 화면 | 7 | 10 | 15 | **8** | 0.0% |
| ⓑ 환경광만 | 29 | 33 | 38 | **9** | 0.0% |
| ⓒ 조명 켬 | 33 | 68 | 161 | **128** | 0.0% |
| 비교 | 눈에 띄게 바뀐 면적 (화면 값 30 이상 차이) |
|---|---|
| ⓑ → ⓒ 조명을 켰을 때 | **55.3%** |
| ⓐ → ⓒ 7주차 화면과 비교 | **71.0%** |
| ⓒ 색 — 따뜻한 픽셀 / 푸른 픽셀 | 50.6% / 1.3% |
```

### 측정 #4 — 그림자 전후 (Console 원문)

| | 고치기 전 (TilemapCollider2D) | 고친 뒤 (CompositeCollider2D) |
|---|---|---|
| 그늘 면적 | **0.0%** | **6.6%** |
| 그늘 자리 밝기 끔 → 켬 | 0 → 0 | 88 → 37 |
| 그늘 깊이 | 0% | **58%** (1 − 37 ÷ 88) |

```text
[측정] #4 그림자 전후 — 같은 조명 · 고정 카메라 · 캐릭터 숨김      ← 고친 뒤
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| ⓒ 그림자 끔 | 30 | 67 | 161 | **131** | 0.0% |
| ⓓ 그림자 켬 | 29 | 60 | 161 | **132** | 0.0% |
| 그늘 (ⓒ → ⓓ에서 화면 값이 30 이상 낮아진 곳) | 값 |
|---|---|
| 그늘 면적 | **6.6%** |
| 그늘 자리 밝기 끔 → 켬 | 88 → 37 |
| 그늘 깊이 | **58%** |
```

[고치기 전 원문](measurements/measure4-before-fix.txt) · [고친 뒤 원문](measurements/measure4-after-fix.txt)

### 측정 #6 — 조명과 그림자의 비용 (Console 원문)

```text
| 조건 | 조명 수 | 그림자 조명 수 | DrawCalls | SetPass | 렌더 텍스처 수 | 렌더 텍스처 메모리 |
|---|---|---|---|---|---|---|
| ⓐ 환경광만 | 0 | 0 | 11 | 16 | 21 | 165.3 MB |
| ⓑ 우리 조명 · 그림자 끔 | 4 | 0 | 20 | 25 | 24 | 169.2 MB |
| ⓒ 우리 조명 · 횃불과 랜턴만 그림자 | 4 | 2 | 36 | 65 | 29 | 179.6 MB |
| ⓓ 우리 조명 · 전부 그림자 | 4 | 4 | 52 | 105 | 33 | 187.5 MB |
| ⓔ ⓓ + 조명 8개 · 그림자 끔 | 12 | 4 | 68 | 121 | 33 | 187.5 MB |
| ⓕ ⓓ + 조명 8개 · 그림자 켬 | 12 | 12 | 132 | 281 | 49 | 219.1 MB |
| ⓖ ⓓ + 조명 16개 · 그림자 켬 | 20 | 20 | 212 | 457 | 65 | 250.8 MB |
```

| 조명 하나 | 일반 = (ⓔ − ⓓ) ÷ 8 | 그림자 = (ⓕ − ⓔ) ÷ 8 |
|---|---:|---:|
| DrawCalls | +2 | **+8** |
| SetPass | +2 | **+20** |
| 렌더 텍스처 | 0 | **+2장** |
| 메모리 | 0 | **+3.95 MB** |

검산: 960×540(Render Scale 0.5) × 4바이트 = 1.98 MB, 레이어 묶음(Light Batch)이 2개라 2장 = 3.96 MB. 그림자 조명(추가분)은 일반 조명보다 DrawCalls 4배, SetPass 10배다. ⓑ → ⓒ → ⓓ처럼 그림자 조명 수가 늘 때 SetPass가 25 → 65 → 105로 가장 크게 늘었다. 절대값은 PDF 예시(ⓐ 14 / 19 …)와 다르지만, 조명 하나 · 그림자 하나의 증가분은 PDF와 같다.

## 그림 — week8_before_after.png

왼쪽: 7주차 화면(측정 화면이라 캐릭터 없음) · 가운데: 조명 · 오른쪽: 조명 + 그림자

![8주차 7주차 · 조명 · 그림자](../Assets/CG2Week8/Captures/week8_before_after.png)

## 기둥 사이를 걷는 GIF

Play 중 WASD로 기둥 사이를 걸으며 K(그림자) · L(조명) 키를 눌렀다 (약 10초, 직접 플레이 · macOS 화면 기록 → Game 뷰만 잘라 GIF 변환).

![기둥 사이를 걷는 GIF](screenshots/week8_walk_pillars.gif)

왼쪽 위 209초 걷기(그림자가 랜턴 반대쪽) · 오른쪽 위 213초 K 키 그림자 끔 · 왼쪽 아래 214초 L 키 방향 있는 조명 끔 · 오른쪽 아래 215초 다시 켬

![걷기 · K · L 키 장면](screenshots/4-1-play-walk-k-l-keys.png)

## 단계별 실습 기록

### 패키지 임포트

7주차 완료 상태에서 `File → Save`(Ctrl+S) → `Assets → Import Asset Package...`(Unity 6.6에서 PDF의 Import Package → Custom Package 메뉴 이름) → `8주차_CG2Week8.unitypackage`. ["Missing Signature" 창](screenshots/0-import-missing-signature.jpg)은 PDF 안내대로 Import했다. `CG2 Lab → 8주차` 메뉴 **17개 + 되돌리기 3개**와 컴파일 오류 0개를 확인했다.

### 1단계 — 어두운 필드 만들기

- **1-1** Play → 측정 #1 (위 표) → Stop
- **1-2** 그림 다시 칠하기: 바닥 tile_ground_32.png 2.8% → **48.1%**, 벽 tile_wall_32.png 8.6% → **36.7%**, 원본 `Assets/CG2Week8/Backup/`에 백업, [테마 Apply Scene Tone 끔](screenshots/1-2-cg2-theme-scene-tone-off.jpg)
- **(직접) 전역 조명**: Global Light 2D Color **115, 140, 255** · Intensity **0.06** / CG2 Entity Light Color **178, 199, 255** · Intensity **0.15** — Inspector Color 창(RGB 0-255)에서 입력. [바닥 조명 색](screenshots/1-3-global-light-color.jpg) · [0.06](screenshots/1-3-global-light-0.06.jpg) · [캐릭터 조명 색](screenshots/1-3-entity-light-color.jpg) · [0.15](screenshots/1-3-entity-light-0.15.jpg)
- **1-3** 환경광 검사: Apply Scene Tone 꺼짐 ✓ · 바닥 0.06 ✓ · R 0.45 · G 0.55 · B 1.00 ✓ · 캐릭터 0.15 ✓
- **1-4** 측정 #2 — 환경광 세기와 화면 값:

| Global Light 2D Intensity | 바닥 화면 값 | 조명이 쓸 폭 (255 − 바닥) |
|---|---:|---:|
| 1.00 | 140 | 115 |
| 0.50 | 102 | 153 |
| 0.25 | 73 | 182 |
| 0.10 | 45 | 210 |
| **0.06** | **33** | **222** |

세기 0.50에서 화면 값은 102 ÷ 140 = 73% — 6주차 Linear와 같은 관계다. [1단계 원문](measurements/stage1-field.txt) · [#2 원문](measurements/measure2-ambient.txt)

### 2단계 — 빛 놓기

- **2-1 먼저 누르기** → [⚠ 6개](measurements/stage2-lights.txt): 이름 · Color · Intensity 1.5 · Radius Outer 4 · Falloff 0.5 · 위치 (−1.5, 0)
- **(직접)** Test Light → 이름 **Torch** · Position **(−5, 0)** · Color **255, 171, 89** · Intensity **2.5** · Spot 칸 Radius Inner **0.5** / Outer **9** · Falloff Strength **0.15**. [고치기 전](screenshots/2-1-test-light-before.jpg) · [값](screenshots/2-1-torch-values.jpg) · [색](screenshots/2-1-torch-color.jpg)
- **2-1 다시** → 모두 ✓ (깜빡임 CG2Torch · 비교 키 L · K 붙음, 마우스 따라가기 해제)
- **2-2** 가로등: Street Lamp 1 (−9, 4.5) · Street Lamp 2 (9, −4.5) · 20° / 100° · Radius 9 · Intensity 1.8
- **2-3** 투사체 불빛: Projectile.prefab 안 'Projectile Glow' · Radius 2.5 · Intensity 1.5 · Normal Maps Disabled · Shadows 끔
- **2-4** 측정 #3 (위 표)

### 3단계 — 빛 가리기 (Shadow Caster 2D)

- **3-1** 기둥 6개 — 벽 타일 70칸 추가 (Tilemap_Wall · 충돌도 함께)
- **(직접)** Hierarchy → CG2 GameMap 아래 **Tilemap_Wall** → Inspector 맨 아래 **Add Component** → ["Shadow Caster 2D" 검색](screenshots/3-0-add-component-search.jpg) → 추가. Casting Source가 [TilemapCollider2D로 잡혔다](screenshots/3-0-shadow-caster-added-tilemapcollider.jpg).
- Play로 확인 → [그림자 없음](screenshots/3-0-play-no-shadow.jpg) · 측정 #4 그늘 면적 **0.0%**
- **3-2 검사** → ⚠ Casting Source TilemapCollider2D · 도형 **0개** · Torch Strength 0.75 · Street Lamp 1 · 2 Shadows 끔
- **(직접)** Casting Source [목록](screenshots/3-2-casting-source-dropdown.jpg)에서 [**CompositeCollider2D**](screenshots/3-2-casting-source-composite.jpg) · Torch / Street Lamp 1 / Street Lamp 2 Light 2D → Shadows 접힘 칸 펼치기 → **✓ 켜기 · Strength 1** ([Torch](screenshots/3-2-torch-shadows-strength1.jpg) · [Lamp 1](screenshots/3-2-street-lamp1-shadows.jpg) · [Lamp 2](screenshots/3-2-street-lamp2-shadows.jpg))
- **3-2 다시** → CompositeCollider2D ✓ · 그림자 도형 수 **28** ✓ · 조명 3개 켬 · 1.00 · 0.30 ✓ ([원문](measurements/stage3-shadow.txt))
- **3-3** 측정 #4 다시 → 그늘 면적 **6.6%** · 깊이 58%

### 4단계 — 움직이는 빛과 그림자

- **4-1** 플레이어 랜턴: Radius 7 · Intensity 1.8 · Falloff 0.15 · Shadows 켬 · Strength 1 · Softness 0.3 ([Play 중 Inspector](screenshots/4-1-player-lantern-play.jpg))
- **4-2** 측정 #5 — 그림자 방향:

| 횃불 위치 | 빛 방향 | 그림자 방향 | 차이 | 넓이 |
|---|---:|---:|---:|---:|
| 왼쪽 3유닛 | 180° | 0° | **180°** | 3.8% |
| 오른쪽 3유닛 | 0° | −180° | **180°** | 3.7% |
| 위쪽 3유닛 | 90° | −90° | **180°** | 3.7% |
| 아래쪽 3유닛 | −90° | 91° | **179°** | 3.7% |
| 왼쪽 1.5유닛 | 180° | 0° | **180°** | **11.3%** |
| 왼쪽 5유닛 | 180° | 2° | **178°** | **1.0%** |

그림자는 빛의 정반대로 뻗고, 빛이 가까울수록 넓어진다. [원문](measurements/measure5-direction.txt)

- **랜턴 Softness를 Play 중에 바꿔 보기**: Player Lantern Shadows Softness 0.3 → [0](screenshots/4-3-softness-0.jpg) → [1](screenshots/4-3-softness-1.jpg) → 0.3. Play 중 바꾼 값은 Stop하면 돌아간다.
- **4-3** 메뉴를 두 번: `조명 4개 Shadows → 끔 (빛이 벽을 뚫는다)` → `→ 켬 (벽 뒤가 어둡다)`. 켠 상태로 끝냈다.

| 그림자 끔 | 그림자 켬 |
|---|---|
| ![](screenshots/4-3-shadows-off.jpg) | ![](screenshots/4-3-shadows-on.jpg) |

### 5단계 — 비용 확인과 마무리

- [Renderer2D Light Render Textures](screenshots/5-1-renderer2d-render-scale.jpg): Render Scale **0.5** · Max Light 16 · Max Shadow 1
- [Window → 2D → Light Batching Debugger](screenshots/5-1-light-batching-batch0.jpg): Batch 0 = Ground · Wall (Global Light 2D · Torch · Street Lamp 1 · 2 · Player Lantern), [Batch 1](screenshots/5-1-light-batching-batch1.jpg) = Default · Entity · FX · UI (CG2 Entity Light + 같은 4개). 두 묶음 모두 Shadow Caster Tilemap_Wall.
- **5-1** Play · Unity 창 맨 앞 → 측정 #6 (위 표)
- **5-2** README 캡처 → `Assets/CG2Week8/Captures/week8_before_after.png`
- Stop → Ctrl+S → **5-3 체크포인트**:

```text
[검증] 8주차 체크포인트 — 경고 0개
        [필드]   ✓ 바닥 반사율 48.1%  ✓ 환경광 0.06  ✓ 캐릭터 조명 0.15
        [조명]   ✓ 횃불  ✓ 가로등 2개  ✓ 플레이어 랜턴
        [그림자] ✓ Shadow Caster 2D  ✓ 도형 28개  ✓ 그림자 조명 4개
        [색 공간] ✓ Linear
        [측정]   ✓ #1  ✓ #2  ✓ #3  ✓ #4  ✓ #5  ✓ #6
                 ✓ 명암 폭 8 → 128
                 ✓ 그늘 면적 6.6% · 깊이 58%
        [README] ✓ 전·후 캡처
        체크포인트: Shadow Caster 2D가 정상 연동되어 빛 가림에 의한 그림자가 자연스럽게 생성되는가?
```

## 오늘의 질문에 답하기

| 질문 | 답 (이번 실측) |
|---|---|
| ① 왜 밋밋했나? | 바닥 반사율 2.8% · 명암 폭 8 |
| ② 어둠은 무엇으로? | 조명으로. 그림은 밝게(48.1%), 환경광은 낮게(0.06) → 명암 폭 128 |
| ③ 그림자가 없다? | Casting Source가 TilemapCollider2D(도형 0개) → CompositeCollider2D(28개) |
| ④ 그림자 조명의 값? | DrawCalls +8 · SetPass +20 · +3.95 MB (이번 게임) → 효과가 큰 조명(랜턴 · 횃불)에만 |

## 측정 조건 · 기록 보충

- 측정 #3의 ⓑ 밝은 쪽 5%가 38(PDF 37)이라 명암 폭이 9(PDF 8), ⓐ → ⓒ 바뀐 면적이 71.0%(PDF 71.3%)다. 실측값 그대로 적었다. 나머지 #1 · #2 · #4 · #5와 #6의 증가분은 PDF와 같다.
- 제공 도구가 측정 #6 첫 줄에 `Game 뷰 1038×1114`로 찍는 것은 에디터 메뉴 콜백에서 `Screen.width/height`가 에디터 창 크기를 돌려주기 때문이다(6 · 7주차와 같은 현상). Game 뷰는 Full HD (1920×1080)로 설정했고, 그림자 조명 하나의 메모리 +3.95 MB가 960×540 × 4바이트 × 2장과 일치한다.
- 측정 #4는 PDF 19쪽 순서대로 고치기 전(0.0%)에 한 번, 고친 뒤(6.6%)에 한 번 실행했다.
- 제공 패키지의 코드는 수정하지 않았다.

## 직접 플레이로 확인한 부분

자동 입력(computer-use)의 키보드는 게임의 Input System에 전달되지 않아(Play 중 D 키를 눌러도 [Player 위치가 그대로](screenshots/4-1-hold-d-no-move.jpg)), 아래 항목은 직접 키보드로 플레이하며 화면을 녹화했다.

- [x] PDF 24쪽 — Play 중 **WASD로 기둥 사이 지나가기** · 기둥 그림자가 랜턴 반대쪽으로 돌아간다
- [x] PDF 24 · 26쪽 — **K 키**(그림자 끄기/켜기) · **L 키**(방향 있는 조명 끄기/켜기). 녹화 프레임 평균 밝기가 L 구간에서 85 → 43으로 떨어졌다가 돌아왔다
- [x] PDF 32쪽 — **기둥 사이를 걷는 짧은 GIF**

## 참고 자료

- 「8주차 2D 라이트와 그림자(수정됨).pdf」 32쪽
- `8주차_CG2Week8.unitypackage` (`Assets/CG2Week8`, 패키지 [README](../Assets/CG2Week8/README.md))
- `cg2_w8_lights_shadows.html` — 개념 보조 자료로 확인했다. Unity 측정값은 HTML 값으로 대체하지 않았다.
