# 기말보고서 — 7~12주차 변경점 · Web 빌드 측정

[← 주차별 목록](../README.md) · 기준: 12주차 PDF 35~36쪽 「기말보고서 ① · ②」

**20201000 윤치혁 · 2026-12-17 · Unity 6000.6.4f1 / URP 17.6 / Web(WebGL 2) · Mac (Apple M2 Pro) · Chrome · 화면 주사율 120 Hz**

> **핵심** — 그림자 · 노멀 맵을 모두 켠 최종 게임 Ⓐ를 그대로 쓴다. Web 빌드에서 세 조건 모두 평균 **8.33 ms (120 FPS)** 로 같았고, 가장 느린 프레임도 Ⓐ가 가장 낮았다(14.9 · 15.7 ms). 에디터에서 가장 비쌌던 그림자 조명(SetPass +20)은 이 PC의 Web에서는 프레임 시간을 늘리지 않았다 — **에디터 숫자는 방향만 알려 주고, 최종 결정은 Web 빌드 숫자로 했다.**

---

## 문제 1. 변경점 표

참고값은 **수업 시간 측정만** 적었다(과제 측정은 쓰지 않음). 「PDF」는 12주차 PDF 35쪽 표의 값, 「내 측정」은 각 주차 README의 같은 측정 번호 값이다.

| 주차 | 넣은 것 | 수업의 에디터 측정 (참고값) | 내가 바꾼 값 · 이유 |
|---|---|---|---|
| 7 | 노멀 맵 입체감 | PDF: 입체감 0 → 23.6 · 렌더 텍스처 +3개 · +7.9 MB (#3)<br>내 측정: 플레이어 입체감 **0.0 → 19.7** · DrawCalls +5 · SetPass +2 · 렌더 텍스처 **+3.9 MB** (#3-2) | 점 조명 4개(Torch · Street Lamp 1 · 2 · Player Lantern) Normal Maps **Disabled → Accurate · Distance 1**. 기본값 Disabled면 노멀 맵을 연결해도 화면이 그대로(0.0)라서. 노멀 버퍼가 PDF의 절반(3.9 MB)인 것은 Metal에서 픽셀당 2바이트이기 때문으로 추정 ([7주차](../week07/README.md)) |
| 8 | 2D 조명 · 그림자 | PDF: 그림자 조명 1개 = DrawCalls +8 · SetPass +20 · +3.95 MB (#6)<br>내 측정: 그림자 조명 **DrawCalls +8 · SetPass +20 · 렌더 텍스처 +2장 · +3.95 MB**, 일반 조명은 +2 · +2 · 0 (#6) | 환경광 **0.06(푸른빛)** · 그림은 밝게(바닥 48.1%) → 명암 폭 8 → **128**. 벽 그림자 Casting Source **TilemapCollider2D → CompositeCollider2D**(도형 0 → 28개) · Shadows Strength 1. 그림자가 비싸서 그림자는 효과가 큰 조명 4개에만 켰다 ([8주차](../week08/README.md)) |
| 10 | 피격 플래시 | PDF: DrawCalls · SetPass 같음 (#4) · 복사본은 개수만 는다 (#6)<br>내 측정: 공유 ⓑ와 전부 복제 ⓔ 모두 **DrawCalls 34 · SetPass 22**, 머티리얼만 **+20** (#6) | `SG_HitFlash`의 FlashColor **HDR Intensity 2 (4, 4, 4)**. Sprite Lit은 조명을 곱해서 흰색 플래시도 조명 밖에서 96(회색)이라 → 255로 맞췄다. 값 넣기는 URP 권장 `.material` 복사본 + `OnDestroy`에서 Destroy ([10주차](../week10/README.md)) |
| 11 | 디졸브 소멸 | PDF: 복사본은 죽는 적만 (#5) · 풀 장부 = 실제 (#6)<br>내 측정: 동시에 죽어도 진행도가 섞이지 않음(공유 5/5 → 복사본 **1/5**) · 66마리를 잡아도 오브젝트 **25개** · 장부 **1 = 1** (#5 · #6) | 스타일 **화염** — NoiseScale 40 · EdgeWidth 0.08 · 주황 (1, 0.42, 0.08) · **Intensity 3**. 조명 밖에서 Intensity 0은 경계 밝기 71로 몸 색과 구분이 안 되고, 3에서 177이 되어 어두운 곳에서도 타는 띠가 보여서 ([11주차](../week11/README.md)) |
| 12 | 마법진 · 폭발 · 꼬리 | PDF: 폭발 10개 2.97 ms · 흔한 실수 GC 411 → 2640 B (#6)<br>내 측정: 폭발 10개 **400 B · 1.83 ms** · 흔한 실수(GetComponentsInChildren) **2640 B** (#6) | 총알 Trail Time **0.15** + `Init`에서 `Clear()` · `Retire`에서 `emitting = false` → 풀에서 다시 나온 총알의 긴 선 11발 → **0발**. 폭발은 섬광 · 파편 · 연기 세 층(PDF 값 그대로). 과제로 피격 불꽃 `FX_HitSpark`를 더했다 ([12주차](../week12/README.md)) |

---

## 문제 2. Web 빌드에서 세 조건 측정 방법

### 조건 — 에디터 비용 순서로 하나씩 끈다

| 조건 | 내용 | 고른 근거 (내 에디터 측정) |
|---|---|---|
| **Ⓐ 최종** | 모두 켠 내 게임 — 점 조명 4개 Shadows ✓ · Normal Maps Accurate | — |
| **Ⓑ 하나 끔** | 점 조명 4개의 **Shadows 끔** | 에디터 비용이 가장 큰 것 = 그림자 조명 1개 **DrawCalls +8 · SetPass +20 · +3.95 MB** (8주차 #6) |
| **Ⓒ 또 하나 끔** | Ⓑ + 점 조명 4개의 **Normal Maps Disabled** | 두 번째로 큰 것 = 노멀 맵 **DrawCalls +5 · SetPass +2 · +3.9 MB** (7주차 #3-2) |

폭발(12주차 #6, 10개 1.83 ms)은 끄지 않았다 — PDF ③이 「폭발이 겹치는 구간 포함」 장면을 요구하기 때문이다. 피격 플래시 · 디졸브는 에디터에서 DrawCalls · SetPass가 늘지 않았다(10주차 #6 · 11주차 #5). 조명 값은 Inspector의 Shadows · Normal Maps 칸과 같은 값을 메뉴 `CG2 Lab → 기말보고서 → 조건 Ⓐ · Ⓑ · Ⓒ`로 바꾸고 씬을 저장했다([도구](../Assets/CG2FinalReport/Editor/FinalReportLab.cs)). 측정이 끝난 뒤 Ⓐ로 되돌렸다.

### 측정 순서 (PDF 36쪽 ①~④)

1. `File → Build Profiles` → Web 프로필(Active) → **Development Build ✓ · Autoconnect Profiler ✓** ([화면](screenshots/build-profile-dev-autoconnect.jpg))
2. **Build And Run** → `BuildWebFinalA` · `B` · `C` → 브라우저(Chrome)가 열리고 Profiler 대상이 **Autoconnected Player**로 붙는다
3. 같은 장면 **30초** — 직접 WASD로 움직이며 적을 잡아 폭발이 겹치게 했다(레벨업 창 포함). 로딩 프레임이 섞이지 않게 **로딩이 끝나고 3초 뒤부터** 30초를 쟀다
4. 조건마다 **두 번**(새로고침) · 같은 Chrome 창 · 창 크기 고정(측정 동안 바꾸지 않음)

값은 Profiler가 받은 프레임 데이터(CPU Usage 그래프 · Hierarchy와 같은 데이터)에서 평균 · 가장 느린 프레임 · 그 프레임 GC Alloc을 계산했다 — 메뉴 `CG2 Lab → 기말보고서 → 측정`. 프레임 하나하나의 원본은 `*-frames.csv`에 있다.
**빌드 크기 · 첫 화면**은 PDF대로 **Development Build를 끈 빌드**(`BuildWebReleaseA` · `B` · `C`)로 한 번 더 쟀다 — 빌드 폴더 전체 크기, 처음 여는 주소로 열어 로딩 막대가 사라지고 게임 첫 화면이 나올 때까지.

### 측정값 표 (두 번 모두 · 원문은 [measurements/](measurements/))

| 조건 | 회 | 평균 프레임 | 가장 느린 프레임 | 그 프레임 GC Alloc | 12 ms 넘은 프레임 | 빌드 크기 (Dev 끔) | 첫 화면 (Dev 끔) |
|---|---|---|---|---|---|---|---|
| Ⓐ 최종 | [1](measurements/A-1.txt) | **8.33 ms · 120 FPS** | **14.90 ms** | 0.28 KB | 3 / 3601 | **52.70 MB** | **0.51초** |
| | [2](measurements/A-2.txt) | 8.33 ms · 120 FPS | 15.70 ms | 0.28 KB | 2 / 3601 | | |
| Ⓑ 그림자 끔 | [1](measurements/B-1.txt) | 8.34 ms · 120 FPS | 23.70 ms | 0.26 KB | 6 / 3598 | 52.72 MB | 0.57초 |
| | [2](measurements/B-2.txt) | 8.34 ms · 120 FPS | 24.50 ms | 0.29 KB | 4 / 3597 | | |
| Ⓒ 그림자 + 노멀 맵 끔 | [1](measurements/C-1.txt) | 8.33 ms · 120 FPS | 15.50 ms | 61.97 KB | 4 / 3601 | 52.72 MB | 0.64초 |
| | [2](measurements/C-2.txt) | 8.34 ms · 120 FPS | 19.60 ms | 61.66 KB | 4 / 3600 | | |

- 30초 동안 받은 프레임 3597~3601개 · 95% 지점은 모든 회차가 **9.3~9.4 ms** · 명중(`CG2 Hit FX`) 25~28번.
- Development Build를 켠 빌드는 81.35 MB(wasm 68.7 MB)였고, 끈 빌드는 52.70 MB(wasm 39.2 MB)다 — [release-builds.txt](measurements/release-builds.txt) · [first-screen.txt](measurements/first-screen.txt).
- 지운 시험 측정(기록은 남김): [A-0](measurements/A-0-시험-시작포함.txt)은 시작 프레임 208 ms가 섞임, [A-2 시험](measurements/A-2-시험-로딩포함.txt)은 로딩 프레임 2300 ms가 섞임, [B-2 시험](measurements/B-2-시험-3초끊김.txt)은 새로고침 전 화면이 섞여 3초에 끊김 → 측정 방법을 고친 뒤 다시 쟀다.

| Web 화면 (Ⓐ · 레벨업 창) | Profiler CPU Usage (Ⓐ · Autoconnected Player) |
|---|---|
| ![Web 화면](screenshots/A-web-game.jpg) | ![Profiler](screenshots/A-profiler-cpu-usage.jpg) |

---

## 문제 3. 다섯 칸 분석

| 칸 | 내용 |
|---|---|
| **조건** | Mac (Apple M2 Pro) · Chrome · 화면 120 Hz · 같은 Chrome 창(크기 고정) · `SampleScene` 처음부터 30초(로딩 3초 뒤) · 직접 조작 · 폭발이 겹치는 구간 포함 |
| **원문** | 위 측정값 표 (조건마다 두 번 모두) · 회차별 [txt](measurements/) · 프레임별 [csv](measurements/) |
| **지표 뜻** | **평균 프레임** — 한 화면을 그리는 데 걸린 시간의 평균, 작을수록 좋다(16.67 ms = 60 FPS, 8.33 ms = 120 FPS)<br>**가장 느린 프레임** — 30초 중 가장 높은 막대, 순간적으로 멈칫한 정도<br>**GC Alloc** — 그 프레임에 새로 잡은 메모리, 쌓이면 GC가 돌며 멈칫한다<br>**빌드 크기** — 사용자가 내려받는 양 · **첫 화면** — 주소 입력부터 게임이 보일 때까지 |
| **읽는 법** | ① **Ⓐ → Ⓒ 변화**: 평균은 세 조건 모두 8.33~8.34 ms로 **같다** — 이 PC의 Web에서는 그림자 · 노멀 맵을 꺼도 평균이 줄지 않았다. 평균이 화면 주사율(120 Hz) 한 칸과 같다는 것은 세 조건 모두 한 프레임 일을 8.33 ms 안에 끝내고 다음 화면을 기다린다는 뜻이다(Web은 브라우저의 화면 갱신에 맞춰 돈다).<br>② **에디터 비교**: 에디터에서는 그림자 조명이 SetPass +20 · DrawCalls +8로 가장 비쌌지만, Web 평균 차이는 0.01 ms 이하다. 에디터 숫자는 「무엇이 비싼가」의 방향만 알려 주고, 이 PC에서는 그 비용이 프레임 예산(8.33 ms) 안에 들어갔다.<br>③ **느린 프레임 원인**: 느린 프레임은 30초 중 2~6개뿐이다(95% 지점 9.3~9.4 ms). Ⓑ의 23.7 · 24.5 ms는 두 번 모두 **측정 시작 1.0초**(게임 초반 첫 전투)에 나왔다 — 그림자를 끈 조합의 셰이더를 처음 쓰는 순간으로 추정한다. Ⓒ의 15.5 · 19.6 ms는 **GC Alloc 62 KB**가 같은 프레임에 있어, 한 번에 많이 만드는 순간(레벨업 창 등)으로 추정한다. Ⓐ는 느린 프레임도 가장 낮다(14.9 · 15.7 ms).<br>④ 크기 · 첫 화면: 세 조건 차이가 0.02 MB · 0.13초로 작다. 크게 달라지는 것은 Development Build 여부(81.35 → 52.70 MB)다. |
| **핵심** | **최종 설정 = Ⓐ (점 조명 4개 Shadows ✓ · Normal Maps Accurate, Development Build 끔 52.70 MB)** — 근거: Web에서 Ⓐ · Ⓑ · Ⓒ 평균이 모두 8.33 ms(120 FPS)로 같고, 가장 느린 프레임도 Ⓐ가 가장 낮으며(14.9 · 15.7 ms), 크기 · 첫 화면 차이도 0.02 MB · 0.13초뿐이라 그림자 · 노멀 맵을 끌 이유가 없다. 단, 측정한 PC가 M2 Pro라 느린 PC에서는 에디터에서 가장 비쌌던 그림자부터 줄여 볼 것이다 |

---

## 제출물

| PDF 36쪽 「제출」 | 위치 |
|---|---|
| 보고서 | 이 문서 |
| Web 화면 | [screenshots/A-web-game.jpg](screenshots/A-web-game.jpg) |
| Profiler 그래프 | [screenshots/A-profiler-cpu-usage.jpg](screenshots/A-profiler-cpu-usage.jpg) · 회차별 원본 [measurements/](measurements/) |
| 영상 | [video/final-A-web-play.mp4](video/final-A-web-play.mp4) — 최종 Ⓐ(Development Build 끈 빌드) 41초 플레이 · 레벨업 창 · 폭발 · 피격 불꽃 (화면 녹화 2580×1502 → 1280×744 · 30 fps로 줄임, 1.8 MB) |

빌드 폴더(`BuildWebFinalA~C` · `BuildWebReleaseA~C`)와 Profiler 원본(`.data`, 파일당 70~110 MB)은 `.gitignore`로 저장소에 올리지 않았다.
