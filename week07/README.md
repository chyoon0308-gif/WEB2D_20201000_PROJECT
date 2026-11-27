# 7주차 — Normal Map과 2D 입체감

[← 주차별 목록](../README.md) · [PDF 대조표](pdf-audit.md) · [체크포인트](measurements/checkpoint.txt)

**20201000 윤치혁 · 2026-11-27 · Unity 6000.6.4f1 / URP 17.6 / Metal / Apple M2 Pro**  
Game 뷰 **Full HD (1920×1080) · Play Focused**, Color Space **Linear**, 테스트 조명 Normal Maps **Accurate · Distance 1**.

## 요약 3줄

1. 같은 그림이라도 노멀 맵이 있으면 픽셀마다 보는 방향이 달라 빛 쪽만 밝아진다 — 실험 씬 기사 A 4.3 → 기사 B **24.7**, sRGB ON 실수(기사 C)는 빛 → 에서 평균 106 → 64로 어두워진다.
2. 노멀 맵은 높이를 추측해 기울기를 구해 만든다 — 캐릭터는 **혼합**(울퉁불퉁 23%), 타일은 **밝기**(외곽은 0°)로 만들고 Sprite Editor → Secondary Textures에 `_NormalMap`으로 5/5 연결했다.
3. 새 조명의 Normal Maps 기본값은 **Disabled**라 연결해도 화면이 그대로다 — Accurate · Distance 1로 바꾸자 우리 게임 플레이어 입체감 점수 **0.0 → 19.7**, 비용은 DrawCalls **+5** · SetPass **+2** · 렌더 텍스처 **+3.9 MB** · 그림 메모리 **+148.4 KB**.

## PDF 제출 기록표

학번 **20201000** · 이름 **윤치혁** · 측정 일시 **2026-11-27 16:29~16:41 KST** · Game 뷰 **1920×1080**

| 측정 | 적을 값 | 결과 |
|---|---|---|
| #1 실험 씬 | 기사 A · B · C 점수 | A **4.3** · B **24.7** · C **19.8** |
| #1 실험 씬 | 전체 평균 (빛 ← / →) | A 106 / 105 · B 96 / 99 · C **106 / 64** |
| #3-1 플레이어 | Disabled · Accurate 점수 | **0.0** → **19.7** |
| #3-2 비용 | ⓑ Disabled DrawCalls · SetPass · 메모리 | 14 · 18 · 181.2 MB |
| #3-2 비용 | ⓓ Accurate DrawCalls · SetPass · 메모리 | 19 · 20 · 185.1 MB |
| #3-2 비용 | 차이 (ⓓ − ⓑ) | **+5 · +2 · +3.9 MB** |

## 측정 #1 — 실험 씬 (Console 원문)

```text
[측정] #1 실험 씬 — 빛을 대상의 왼쪽(←) · 오른쪽(→)에 두고 잰 밝기 (흑백 0~255)
| 대상 | 빛 ← : 왼쪽 / 오른쪽 | 빛 → : 왼쪽 / 오른쪽 | 입체감 점수 | 전체 평균 ← / → |
|---|---|---|---|---|
| ① 공 (정답 노멀) | 179 / 106 | 103 / 178 | **74.0** | 143 / 140 |
| ② 기사 A 노멀 없음 | 113 / 100 | 107 / 103 | **4.3** | 106 / 105 |
| ③ 기사 B 노멀 있음 | 113 / 78 | 92 / 107 | **24.7** | 96 / 99 |
| ④ 기사 C sRGB ON | 117 / 96 | 54 / 73 | **19.8** | 106 / 64 |
        측정 조명: 거리 감쇠 없음(반경 안쪽 = 바깥쪽) · 세기 1 · Normal Map Distance 2.5 · 대상 폭의 1.3배 거리
```

기사 B는 기사 A의 약 6배. 기사 C는 점수만 보면 B와 비슷하지만 **빛 → 일 때 전체 평균이 106 → 64(약 40%)로 떨어진다** — sRGB가 128(0.5)을 0.22로 '펴서' 읽어 평평한 면이 왼쪽 아래로 기운 것이다. PDF 예시와 기사 C 점수만 0.2 다르며(20.0 → 19.8) 실측값을 그대로 적었다.

![측정 #1 비교 — 위: 빛 ← · 아래: 빛 →](../Assets/CG2Week7/Captures/measure1_lab_left_right.png)

## 측정 #2 — 노멀 맵 만드는 방법 3가지 (Console 원문)

```text
[측정] #2 노멀 맵 만드는 방법 비교 — 세 방법 모두 세기 6 · 경사 12px · 디테일 0.2
| 그림 | 방법 | 평균 기울기 | 울퉁불퉁 (안쪽 30° 넘게 기운 픽셀) | 빛 ← 일 때 왼쪽 − 오른쪽 (캐릭터만) |
|---|---|---|---|---|
| 플레이어 | 밝기 | 43° | 69% | +3 |
| 플레이어 | 외곽 | 24° | 8% | +15 |
| 플레이어 | 혼합 | 30° | 23% | +15 |
| 적 | 밝기 | 31° | 40% | +14 |
| 적 | 외곽 | 23° | 5% | +24 |
| 적 | 혼합 | 27° | 10% | +27 |
| 벽 타일 | 밝기 | 14° | 19% | — |
| 벽 타일 | 외곽 | 0° | 0% | — |
| 벽 타일 | 혼합 | 3° | 0% | — |
```

우리 게임의 플레이어 · 적은 5주차에 직접 만든 **로봇 · 드론**이라 PDF의 기사 예시와 숫자는 다르지만 결론은 같다. 밝기는 선마다 홈이 파이고(69%), 외곽은 매끈하지만 무늬가 사라지며, 혼합이 몸은 둥글고 디테일이 조금 남는다. 벽 타일은 투명 가장자리가 없어 외곽 = 0° → **캐릭터 = 혼합, 타일 = 밝기**.

![측정 #2 — 플레이어 (줄: 밝기 · 외곽 · 혼합 / 칸: 원본 · 노멀 맵 · 빛 ← · 빛 →)](../Assets/CG2Week7/Captures/method_player_robot.png)

[적 비교](../Assets/CG2Week7/Captures/method_enemy_drone.png) · [벽 타일 비교](../Assets/CG2Week7/Captures/method_tile_wall_32.png)

## 측정 #3 — 우리 게임: 입체감과 비용 (Console 원문)

Play → 적이 나온 뒤(5초) 메뉴 5-1. 게임이 정지된 같은 프레임에서 측정했다.

```text
#3-1 입체감 — 측정 조명(거리 감쇠 없음 · 세기 1 · Distance 1)을 대상 왼쪽/오른쪽 1.3유닛에 두고 잰 밝기
| 대상 | 조명 설정 | 빛 ← : 왼쪽 / 오른쪽 | 빛 → : 왼쪽 / 오른쪽 | 입체감 점수 |
|---|---|---|---|---|
| 플레이어 | Disabled (노멀 맵 무시) | 131 / 127 | 131 / 127 | **0.0** |
| 플레이어 | Accurate (노멀 맵 사용) | 111 / 88 | 91 / 108 | **19.7** |
| 적 (가장 가까운) | Disabled (노멀 맵 무시) | 141 / 143 | 141 / 143 | **0.0** |
| 적 (가장 가까운) | Accurate (노멀 맵 사용) | 124 / 99 | 97 / 125 | **27.1** |
#3-2 비용 — 테스트 조명 하나 (Stats 창과 같은 값)
| 조건 | DrawCalls | SetPass | 렌더 텍스처 수 | 렌더 텍스처 메모리 |
|---|---|---|---|---|
| ⓐ 테스트 조명 없음 | 12 | 16 | 24 | 181.2 MB |
| ⓑ 조명 · Normal Maps Disabled | 14 | 18 | 24 | 181.2 MB |
| ⓒ 조명 · Fast | 19 | 20 | 27 | 185.1 MB |
| ⓓ 조명 · Accurate | 19 | 20 | 27 | 185.1 MB |
#3-3 텍스처 메모리 — 노멀 맵 파일
| 그림 | 원본 (크기 · 포맷 · 메모리) | 노멀 맵 (포맷 · 메모리) |
|---|---|---|
| 플레이어 | 64×64 · RGBA32 · 16 KB | RGB24 · 12 KB |
| 적 | 48×48 · RGBA32 · 9 KB | RGB24 · 6.8 KB |
| 투사체 | 24×24 · RGBA32 · 2.3 KB | RGB24 · 1.7 KB |
| 벽 타일 | 128×128 · RGBA32 · 64 KB | RGBA32 · 64 KB |
| 바닥 타일 | 256×64 · RGBA32 · 64 KB | RGBA32 · 64 KB |
| 합계 | 155.3 KB | **+148.4 KB** |
        Sprite Atlas: 플레이어 그림은 'sactx-0-128x128-Uncompressed-Atlas_World-18b2d2fe'(128×128)에 들어 있고, 노멀 맵도 같은 배치의 페이지 '_NormalMap'(128×128)로 함께 묶였다 → 배칭은 그대로 · 아틀라스 메모리 2배
```

- **입체감**: 같은 그림 · 같은 조명인데 Normal Maps 한 칸으로 플레이어 0.0 → 19.7, 적 0.0 → 27.1. Disabled는 빛이 어디 있든 131 / 127로 같다(방향 계산을 안 한다).
- **비용**: 조명 하나(ⓐ→ⓑ) DrawCalls +2. 노멀 맵을 켜는 순간(ⓑ→ⓒ) 스프라이트를 한 번 더 그리는 패스로 DrawCalls +5 · SetPass +2, 노멀 버퍼로 렌더 텍스처 +3장 · +3.9 MB. ⓒ Fast와 ⓓ Accurate는 개수 · 메모리가 같다(차이는 픽셀 계산 정밀도).
- **그림 메모리**: 캐릭터 노멀 맵은 RGB24라 원본의 75%다. 이 프로젝트의 타일 노멀 맵은 RGBA32로 임포트되어 원본과 같은 크기라 합계가 PDF(+116.4 KB)보다 큰 **+148.4 KB**로 나왔다. Sprite Atlas에는 `_NormalMap` 페이지가 함께 묶여 배칭은 그대로다.
- PDF 예시(19→21→31, +7.9 MB)와 절대값이 다른 것은 화면의 적 수 · 조명 · 레이어 구성 · 렌더 텍스처 포맷이 다르기 때문이다. PDF 안내대로 **같은 측정 안의 차이**만 비교한다.

## 그림 3장 · 조명 GIF (Captures 폴더)

**5-2 README 캡처** — 위: Normal Maps Disabled (빛 ← · 빛 →) · 아래: Accurate (빛 ← · 빛 →). 아래 줄만 밝은 면이 빛을 따라 바뀐다.

![노멀 맵 끄기 · 켜기 나란히](../Assets/CG2Week7/Captures/week7_normalmap_before_after.png)

**조명을 움직이는 GIF** — 게임 씬 편집 중 씬 뷰에서 Test Light를 X −1.5 → +1.5로 옮겼다. 왼쪽 칸 = **Accurate**(밝은 면이 조명을 따라 왼쪽 → 오른쪽으로 옮겨 감), 오른쪽 칸 = **Disabled**(어디서 비춰도 같은 명암). 씬 뷰라 기즈모와 Cameras 오버레이가 함께 보인다.

![조명 이동 GIF — 왼쪽 Accurate · 오른쪽 Disabled](screenshots/week7_light_move.gif)

[같은 장면 정지 그림 — 위: 조명 ← · 아래: 조명 →](screenshots/edit-scene-light-left-right.png)

## 단계별 실습 기록

### 패키지 임포트

6주차 완료 상태에서 `File → Save`(Ctrl+S) → `Assets → Import Asset Package...`(Unity 6.6에서 PDF의 Import Package → Custom Package 메뉴 이름) → `7주차_CG2Week7.unitypackage`. "Missing Signature" 확인 창은 PDF 안내대로 Import했다. `CG2 Lab → 7주차` 메뉴 **16개 + 되돌리기 3개**와 컴파일 오류 0개를 확인했다.

![Missing Signature 확인 창](screenshots/0-import-missing-signature.jpg)

### 1단계 — 노멀 맵이 있는 것과 없는 것

- **1-1** 실험 씬을 열고, 선택된 Test Light를 씬 뷰에서 이동 도구(W)로 [왼쪽](screenshots/1-1-light-left.jpg) · [오른쪽](screenshots/1-1-light-right.jpg)으로 끌어 ②는 밝기만, ③은 밝은 면이 따라 움직이는 것을 봤다.
- **1-2** 다섯 대상 모두 셰이더는 `Sprite-Lit-Default`, 다른 칸은 보조 텍스처 `_NormalMap` 하나뿐이다(기사 A는 없음).
- **1-3** 공 노멀 맵 다섯 지점: 가운데 128,128,255 → +0.00,+0.00,+1.00 · 왼쪽 끝 8,128,173 → −0.94,+0.00,+0.36 · 오른쪽 끝 246,128,173 → +0.93 … (방향 = 색 ÷ 255 × 2 − 1)
- **1-4** 측정 #1 (위 표) · **1-5** 게임 씬으로 돌아가기

[1단계 Console 원문](measurements/stage1-console.txt)

### 2단계 — 노멀 맵 만들기

- **2-1** 측정 #2 (위 표)
- **2-2 스튜디오**: 열면 플레이어 그림 대신 5주차 Sprite Atlas 텍스처(`Atlas_World`)가 자동으로 들어와 [저장 위치가 `Atlas_World_n.png`로 잡혔다](screenshots/2-2-studio-atlas-autoload.jpg). ① 그림 고르기 칸에서 `CG2Week5/MyArt/Characters/player_robot.png`(64×64)를 직접 골랐다.

| 스튜디오 설정 | 평균 기울기 | 울퉁불퉁 | 빛 ← 명암 차 | 화면 |
|---|---:|---:|---:|---|
| 권장: 혼합 · 세기 6 · 경사 12 · 디테일 0.2 | 30° | **23%** | +15 | [보기](screenshots/2-2-studio-recommended.jpg) |
| 세기 12로 올림 | 45° | 66% | +21 | [보기](screenshots/2-2-studio-strength12.jpg) |
| 디테일 1로 올림 | 51° | 75% | +10 | [보기](screenshots/2-2-studio-detail1.jpg) |
| 권장 + 미리보기 빛 방향 0°(→) | 30° | 23% | +15 | [보기](screenshots/2-2-studio-light-right.jpg) |

권장 설정으로 되돌려 저장 → `player_robot_n.png (64×64)` · 평균 기울기 30° · 울퉁불퉁 23% (캐릭터 10~25% 범위).

- **2-3** 나머지 한 번에 만들기: 적 `enemy_drone_n.png` 48×48 혼합 · 세기 6 · 경사 12px / 투사체 `ai_projectile_orb_n.png` 24×24 혼합 · 경사 **6px** / 벽 `tile_wall_32_n.png` 128×128 밝기 · 세기 4 / 바닥 `tile_ground_32_n.png` 256×64 밝기 · 세기 **2**. 모두 [sRGB OFF · Point · 압축 없음](screenshots/2-3-normalmap-import-settings.jpg).

[2단계 원문](measurements/stage2-3-batch.txt) · [스튜디오 저장 로그](measurements/stage2-2-studio.txt)

### 3단계 — Sprite Editor에서 연결하기 (직접)

`player_robot.png` 선택 → Inspector **Open Sprite Editor** → 왼쪽 위 드롭다운 **Secondary Textures** → **+** → Name ▼ 목록에서 **`_NormalMap`**(직접 타이핑하지 않음, 목록에는 `_MaskTex`도 있음) → Texture 칸에 `player_robot_n` 끌어 넣기 → 창 위쪽 **Apply**.

| 빈 목록 | Name ▼ 목록 | 끌어 넣기 | Apply 후 |
|---|---|---|---|
| ![](screenshots/3-0-secondary-textures-empty.jpg) | ![](screenshots/3-0-name-dropdown.jpg) | ![](screenshots/3-0-texture-assigned.jpg) | ![](screenshots/3-0-applied.jpg) |

- **3-1 검사**: `| 플레이어 | player_robot.png | _NormalMap | player_robot_n.png | ✓ |` — 연결 완료, 아직 화면 변화는 없다(노멀 맵에 반응하는 조명이 없기 때문).
- **3-2 나머지 연결**: 플레이어 · 적 · 투사체 · 벽 · 바닥 **5/5 연결 완료 (이번에 연결 4개) ✓**

[3단계 원문](measurements/stage3-link.txt)

### 4단계 — 테스트 조명으로 비춰 보기

- **4-1 밤 장면**: Global Light 2D(Ground·Wall) 1.00 → **0.25** · CG2 Entity Light(캐릭터) 1.00 → **0.20**
- (직접) `GameObject → Light → Spot Light 2D` → 이름 **Test Light** → Intensity **1.5** · Radius Outer **4** → 플레이어(0, 0) 왼쪽 옆 (−1.5, 0). [생성](screenshots/4-1-spot-light-2d-created.jpg) · [설정](screenshots/4-1-test-light-settings.jpg) · [배치](screenshots/4-1-test-light-left-of-player.jpg)
- **4-2 조명 검사 1회차**: 종류 Point(360°) ✓ · 반경 4.0 ✓ · 세기 1.5 ✓ · **Normal Maps → Quality = Disabled ⚠** · Distance 3.0 ⚠ — 새 조명의 기본값은 Disabled다(질문 ③의 답).
- Inspector → Normal Maps → Quality **Accurate**, Distance **1**로 직접 바꾸고 **4-2를 한 번 더** → 모든 항목 ✓

| 기본값 (Disabled · Distance 3 잠김) | Quality 목록 | 고친 뒤 (Accurate · 1) |
|---|---|---|
| ![](screenshots/4-2-normal-maps-disabled.jpg) | ![](screenshots/4-2-quality-dropdown.jpg) | ![](screenshots/4-2-accurate-distance1.jpg) |

- **4-3 비교**: `Normal Maps → Disabled (평면 — 밝기만 변한다)` ↔ `Normal Maps → Accurate (입체 — 밝은 면이 조명을 따라 움직인다)`. 최종 상태는 Accurate.
- Play 중 조작(`CG2MouseLight`): 마우스를 움직이면 Test Light Position이 마우스를 따라 바뀌고([1](screenshots/4-3-play-mouse-follow-1.jpg) · [2](screenshots/4-3-play-mouse-follow-2.jpg)), **휠**로 조명 높이가 1 → 1.25 → 1.00으로 바뀌었다([Console](measurements/play-mouse-light.txt) · [화면](screenshots/4-3-play-wheel-distance-1.25.jpg)). Stop 후 값은 Play 전(Accurate · Distance 1 · −1.5, 0)으로 돌아갔다.
- **N 키**는 자동 입력(computer-use)으로 눌렀을 때 Input System이 받지 못해 Play 중 화면 확인을 하지 못했다. 같은 끄기 ↔ 켜기 전환은 4-3 메뉴와 위 GIF · 5-2 캡처로 확인했다.

[4단계 원문](measurements/stage4-light.txt) · [4-3 원문](measurements/stage4-3-toggle.txt)

### 5단계 — 우리 게임에서 확인하기

- **5-1** Play → 적이 나올 때까지 5초 → 메뉴 5-1 → 측정 #3 (위 표). [Play 직전 화면](screenshots/5-1-play-enemies-before-measure.jpg)
- **5-2** README 캡처 → `Assets/CG2Week7/Captures/week7_normalmap_before_after.png`
- Stop → Ctrl+S → **5-3 체크포인트**:

```text
[검증] 7주차 체크포인트 — 경고 0개
        [노멀 맵] ✓ 게임 그림 5/5 연결 (_NormalMap · sRGB OFF · 같은 크기)
        [조명]   ✓ 테스트 조명 'Test Light'  ✓ Normal Maps Accurate  ✓ Distance 1.0  ✓ 마우스 추적
                 ✓ 캐릭터 전역 조명 0.20 (밤 장면)
        [색 공간] ✓ Linear
        [측정]   ✓ #1 실험 씬  ✓ #2 방법 비교  ✓ #3 우리 게임
                 ✓ 입체 반응 — 플레이어 입체감 점수 0.0 → 19.7
        [README] ✓ 전·후 캡처
        체크포인트: 2D 라이트의 위치가 바뀔 때 스프라이트 표면 질감이 Normal Map에 의해 실시간 입체 반응을 일으키는가?
```

체크포인트 답: **그렇다 (0.0 → 19.7)**.

## 오늘의 질문에 답하기

| 질문 | 답 (이번 실측) |
|---|---|
| ① 왜 입체처럼 보일까? | 픽셀마다 보는 방향이 달라 빛 쪽만 밝아진다 — 실험 씬 4.3 → **24.7** |
| ② 어떻게 만들고, 무엇이 맞나? | 높이를 추측해 기울기를 구한다 — 캐릭터 혼합(23%) · 타일 밝기(외곽은 0°) |
| ③ 연결했는데 왜 그대로? | 조명의 Normal Maps 기본값 **Disabled** · 이름 오타 · sRGB · Reimport |
| ④ 입체감의 비용은? | DrawCalls **+5** · SetPass +2 · 렌더 텍스처 **+3.9 MB** · 그림 메모리 **+148.4 KB** (이번 게임) |

## 측정 조건 · 기록 보충

- **Game 뷰 해상도**: 측정은 Game 뷰 `Full HD (1920×1080)` · Play Focused에서 했다([설정 화면](screenshots/5-1-game-view-fullhd-play-focused.jpg)). 제공 도구는 Console 첫 줄에 `Game 뷰 1038×1114`라고 찍는데, 에디터 메뉴 콜백에서 `Screen.width/height`가 Game 뷰가 아닌 에디터 창 크기를 돌려주기 때문이다(6주차에 같은 현상을 기록). 노멀 버퍼 증가량 3.9 MB는 1920×1080 × 2바이트(3.96 MB)와 일치하므로, 실제로 1920×1080 크기 버퍼가 만들어졌고 이 환경(Metal)의 버퍼 포맷이 픽셀당 2바이트인 것으로 추정한다(PDF의 7.9 MB는 4바이트 기준).
- 첫 측정은 GIF 녹화를 위해 Game 뷰를 Play Maximized로 바꾼 상태에서 실행했다. 입체감 · DrawCalls · SetPass는 같았고 렌더 텍스처 수 · 메모리만 에디터 창 구성에 따라 달랐다(17장 · 119.0 → 122.9 MB, 차이 +3.9 MB로 같음). Play Focused로 돌려 다시 잰 2회차를 제출값으로 썼다. [1회차 원문](measurements/measure3-game-run1.txt) · [2회차 원문](measurements/measure3-game-run2.txt)
- 조명 GIF는 Play 중 레벨업 창(자동 공격으로 수 초 만에 레벨업)이 화면을 가려 PDF 27쪽 표의 **편집 중 — 씬 뷰에서 직접 확인** 방식으로 찍었다. 프레임을 이어 붙여 GIF로 만들었다.
- 제공 패키지의 코드는 수정하지 않았다. 노멀 맵 5개와 연결은 메뉴 · Sprite Editor로 만든 결과다.

## 참고 자료

- 「7주차 Normal Map과 2D 입체감(수정됨).pdf」 36쪽
- `7주차_CG2Week7.unitypackage` (`Assets/CG2Week7`, 패키지 [README](../Assets/CG2Week7/README.md))
- `7주차_normalmap(통합).html` — 슬라이드 지도 · 측정 #1 · 방법 비교 · 연결 · 조명 · 측정 #3 개념 보조 자료로 확인했다. Unity 측정값은 HTML 값으로 대체하지 않았다.
