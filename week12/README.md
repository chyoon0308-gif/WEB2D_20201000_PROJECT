# 12주차 — 절차적 이펙트와 파티클 (마법진 · 폭발 · Profiler)

[← 주차별 목록](../README.md) · [PDF 대조표](pdf-audit.md) · [체크포인트](measurements/check5-2-checkpoint.txt)

**20201000 윤치혁 · 2026-12-09 · Unity 6000.6.4f1 / URP 17.6 / Metal / Apple M2 Pro**  
Game 뷰 **Full HD (1920×1080) · Play Focused**, Color Space **Linear**. 11주차 완료 상태에서 `12주차_CG2Week12.unitypackage`를 임포트하고 메뉴 `CG2 Lab → 12주차`를 위에서 아래로 따라갔다.

## 요약 3줄

1. **그린다** — Sprite Unlit 그래프 `SG_MagicCircle`에 Polar Coordinates(R · G)로 링(|R − 0.8| → Smoothstep → One Minus) · 마디(G × 6.28 → Sine → Step Edge 0) · 맥동(Time × PulseSpeed → Sine → Remap 0.4 ~ 1)을 곱해 Alpha로 — 텍스처 **0장**, 넓이 18.3% → **9.0%** · 마디 **8**, 측정 #1 회전 **45.0°/초** · 맥동 **2.12초**.
2. **쌓는다** — 측정 #2 동시 파티클 = Rate × Lifetime(Ⓐ 20 · Ⓑ 40 · Ⓔ 1000에서 막힘, PDF와 같은 값). `FX_Explosion` = 섬광(0.12초 · HDR) · 파편(30개 · Stretched Billboard · World) · 연기(8개 · 알파 · Noise) 세 층 — 측정 #3 섬광 0.1초에 끝, 파편 0.5초에 2.8유닛, 연기 1초에 가장 넓다(합친 파티클 31 · 39 · 38 · 22 · 8 · 1).
3. **꼬리 · 사망 · 잰다** — 총알에 Trail Renderer를 달자 풀에서 다시 나온 총알에 긴 선 **11발 · 5.22유닛**, `Projectile`에 `Clear()` · `emitting = false` → **0발 · 0.18 · 152 ms**. `EnemyAI` 다섯 곳으로 타는 동안 불씨 최대 **25** → **802 ms**에 폭발(최대 39). Profiler `CG2 Spawn FX` — 폭발 10개 **400 B · 1.83 ms**, 흔한 실수(GetComponentsInChildren) **2640 B**. 체크포인트 경고 **0개**.

## PDF 제출 기록 — 측정 #1 ~ #6

학번 **20201000** · 이름 **윤치혁** · 측정 일시 **2026-12-09 16:34~17:05 KST** · Game 뷰 **1920×1080**

### 1-2 검사 — 링이 식대로 그려졌을까 (Console 원문)

| 항목 | 링만 이은 뒤 | 마디 · 맥동까지 | PDF (링 → 최종) |
|---|---|---|---|
| 칠해진 넓이 | 18.3% | **9.0%** | 18.2% → 8.9% |
| 링 반지름 | 0.80 | 0.80 | 0.80 |
| 링 두께 (밝은 픽셀 5~95%) | 0.130 | 0.129 | 0.130 |
| 마디 수 | 0 | **8** | 0 → 8 |
| 노드 | Sine ✗ | Polar · Split · Smoothstep · Time · **Sine ✓** | |
| 머티리얼의 텍스처 | 0장 | **0장** | 0장 |

[링만 원문](measurements/check1-2-ring.txt) · [최종 원문](measurements/check1-2-final.txt) · ![마법진 검사](screenshots/week12_circle_check.png)

### 측정 #1 — 마법진이 돌고 숨 쉴까 (Play 중)

```text
[측정] #1 마법진 — 측정 무대 · 4.5초 동안 매 프레임 · 링 위 360점의 밝기
| 회전 속도 | 45.0°/초 (반시계 방향) | Speed 0.785 라디안/초 × 57.3 = 45.0°/초 | ✓ |
| 맥동 주기 | 2.12초 | 2π ÷ PulseSpeed 3 = 2.09초 | ✓ |
| 가장 어두울 때 ÷ 가장 밝을 때 | 0.37 | Remap Out Min 0.4 ÷ 1 = 0.40 | ℹ |
| 표본 | 767프레임 · 평균 6 ms 간격 | | |
| 그림으로 만들었다면 | 512 × 512 RGBA 한 장 = 1 MB · 한 마디 회전 60장 ≈ 60 MB | 셰이더: 무늬 그림 0장 | ℹ |
```

[원문](measurements/measure1-magic-circle.txt) · [게임 화면](screenshots/1-3-play-magic-circle.jpg)

### 측정 #2 — Rate와 Burst, 동시에 몇 개? (Simulate)

| 설정 | 0.1초 | 0.6초 | 1.2초 | 1.8초 | 2.5초 | 4초 | 6초 | 계산 |
|---|---|---|---|---|---|---|---|---|
| Ⓐ Rate 20 · Lifetime 1 | 1 | 11 | 20 | 20 | 20 | 20 | 20 | 20 × 1 = 20 |
| Ⓑ Rate 20 · Lifetime 2 | 1 | 11 | 23 | 35 | 40 | 40 | 40 | 20 × 2 = 40 |
| Ⓒ Burst 20 · Looping 끔 | 20 | 20 | 0 | 0 | 0 | 0 | 0 | 한 번에 → 한 번에 0 |
| Ⓓ Burst 20 × 3번 · 0.5초 간격 | 20 | 40 | 40 | 20 | 0 | 0 | 0 | 0 · 0.5 · 1.0초 |
| Ⓔ Rate 400 · Lifetime 5 · Max 1000 | 39 | 239 | 479 | 719 | 999 | 1000 | 1000 | 2000 → 1000에서 막힘 |
| 내 실험대 (Rate 20 · Lifetime 1 · Bursts 0) | 1 | 11 | 20 | 20 | 20 | 20 | 20 | = Ⓐ |

Ⓐ ~ Ⓔ 모두 PDF와 같은 값. [원문](measurements/measure2-rate-burst.txt)

![Rate vs Burst](screenshots/week12_rate_vs_burst.png)

### 측정 #3 — 세 층이 언제 · 어디까지 보이나 (Simulate)

| 층 · 값 | 0.03초 | 0.1초 | 0.25초 | 0.5초 | 1초 | 1.5초 |
|---|---|---|---|---|---|---|
| Flash 섬광 — 덮은 넓이 | 5.2% | 10.9% | 0.0% | 0.0% | 0.0% | 0.0% |
| Flash 섬광 — 가장 밝은 값 | 225 | 115 | — | — | — | — |
| Debris 파편 — 밝기 · 퍼진 반경 | 255 · 0.3 | 235 · 0.8 | 144 · 1.9 | 25 · 2.8 | — | — |
| Smoke 연기 — 덮은 넓이 | 0.0% | 1.2% | 2.5% | 4.7% | 8.7% | 0.0% |
| 합친 폭발 — 덮은 넓이 | 5.2% | 10.9% | 3.7% | 4.7% | 8.7% | 0.0% |
| 합친 폭발 — 파티클 수 | 31 | 39 | 38 | 22 | 8 | 1 |

섬광 0.1초에 끝 · 파편 0.5초에 2.8유닛 · 연기 1초에 가장 넓다 — PDF 판정과 같다(값 차이는 [PDF 대조표](pdf-audit.md)). [원문](measurements/measure3-explosion-layers.txt)

![폭발 세 층](screenshots/week12_explosion_layers.png)

### 측정 #4 — 다시 쓴 총알에 긴 선이 생길까 (Play 중)

| 항목 | 원래 코드 | Projectile 고친 뒤 | PDF (전 → 후) |
|---|---|---|---|
| 쏜 발사체 · 재사용 | 30발 · 10발 | 30발 · 10발 | 30 · 10 |
| 1유닛보다 긴 칸이 생긴 발사체 | **11발** ⚠ | **0발** ✓ | 10 → 0 |
| 가장 긴 한 칸 | 5.22유닛 | **0.18유닛** | 4.32 → 0.18 |
| 사라진 뒤 꼬리가 남은 시간 | 0 ms ⚠ | **152 ms** ✓ | 0 → 154 ms |

[전 원문](measurements/measure4-trail-before.txt) · [후 원문](measurements/measure4-trail-after.txt)

![긴 선 (고치기 전 · 빨강 = 문제의 꼬리)](screenshots/week12_trail_long_line_before.png)

### 측정 #5 — 타고 · 불씨 날리고 · 터질까 (Play 중)

```text
[측정] #5 사망 연출 — 풀에서 나온 적 1마리 · Health.TakeDamage(최대 체력) · 게임 진행 중
| 시간 | _DissolveAmount | 불씨 파티클 | 폭발 오브젝트 | 폭발 파티클 |
| 3 ms | 0.00 | 0 | 0 | 0 |
| 201 ms | 0.25 | 8 | 0 | 0 |
| 399 ms | 0.50 | 15 | 0 | 0 |
| 700 ms | 0.87 | 24 | 0 | 0 |
| 843 ms | 1.00 | 0 | 1 | 31 |
| 1000 ms | 1.00 | 0 | 1 | 38 |
| 1500 ms | 1.00 | 0 | 1 | 8 |
| 2499 ms | 1.00 | 0 | 0 | 0 |
| 판정 | ✓ 타는 동안 불씨 최대 25개 · ✓ 폭발 시작 802 ms (소멸 0.8초 끝) · 폭발 파티클 최대 39개 |
| 10마리를 한 번에 | 새로 만든 폭발 오브젝트 10개 · 2초 뒤 남은 폭발 0개 |
```

불씨 최대 25 · 802 ms에 폭발 · 최대 39 = 1(섬광) + 30(파편) + 8(연기) · 10마리 → 10개 — PDF와 같다. [원문](measurements/measure5-death-fx.txt)

### 측정 #6 — 폭발 10개를 만드는 데 얼마나 들까 (Profiler · 두 번)

① 'CG2 Spawn FX' — 폭발 10개 × 15번

| 방식 | 새로 만든 | GC Alloc | 시간 평균 · 최대 (1회) | 시간 평균 · 최대 (2회) | PDF |
|---|---|---|---|---|---|
| Ⓐ Instantiate · Destroy | 150개 | **400 B** (두 번 같음) | 1.83 · 2.79 ms | 1.85 · 2.14 ms | 411 B · 2.97 · 3.64 ms |
| Ⓑ Ⓐ + GetComponentsInChildren (흔한 실수) | 150개 | **2640 B** (두 번 같음) | 1.78 · 2.24 ms | 1.81 · 1.94 ms | 2640 B · 2.92 · 3.53 ms |

② 게임 전체 (PlayerLoop · 한 프레임 평균)

| 방식 | GC Alloc (1회 · 2회) | FPS 평균 (1회 · 2회) | GC 실행 (1회 · 2회) |
|---|---|---|---|
| 게임만 | 0.84 · 0.84 KB | 194 · 232 | 4 · 4번 |
| Ⓐ | 0.88 · 0.88 KB | 196 · 188 | 6 · 4번 |
| Ⓑ | 0.90 · 0.91 KB | 201 · 185 | 6 · 5번 |

- Ⓐ 1.83 ms = 60 fps 한 프레임(16.67 ms)의 **11%**(PDF 18%) · 폭발 하나 ≈ 0.18 ms. 시간은 PC마다 다르지만 **GC Alloc은 두 번 다 400 → 2640 B** — PDF와 같은 결론.
- FPS는 두 번 사이에도 185 ~ 232로 흔들린다 → 성능은 FPS가 아니라 Profiler에서 이름(`CG2 Spawn FX`)으로 찾는다.

[1회 원문](measurements/measure6-profiler-run1.txt) · [2회 원문](measurements/measure6-profiler-run2.txt)

![Profiler — CPU Usage · Hierarchy · CG2 Spawn FX (1회, 폭발 프레임 3502)](screenshots/5-1-profiler-cg2-spawn-fx-hierarchy.jpg)

![Profiler — 2회 (폭발 프레임 3455)](screenshots/5-1-profiler-cg2-spawn-fx-run2.jpg)

## 체크포인트 (5-2)

```text
[검증] 5-2 체크포인트 — 12주차
        [셰이더]  ✓ SG_MagicCircle 컴파일  ✓ Polar · Time · Sine  ✓ 링 · 마디 · 텍스처 0장 (1-2)  ✓ 회전 · 맥동 (#1)
        [파티클]  ℹ #2 함  ✓ FX_Explosion 층 3개  ✓ 층마다 Burst  ✓ 층마다 다른 시간 (#3)
        [꼬리]    ✓ Trail Renderer (Time 0.15)  ✓ Init에서 Clear()  ✓ 긴 선 0 · 꼬리가 줄어든다 (#4)
        [사망]    ✓ Embers  ✓ deathFx = FX_Explosion  ✓ 불씨 → 0.8초에 폭발 (#5)
        [성능]    ✓ 폭발 비용을 Profiler 이름으로 읽음 · 흔한 실수의 GC Alloc · 동시 100개 이상 (#6)
        [13주차]  ✓ 섬광 HDR (가장 밝은 채널 4.0)
        경고 0개
```

## 단계별 실습 기록

### 패키지 임포트

11주차 완료 상태에서 저장 → `Assets → Import Asset Package...`(Unity 6.6 메뉴명) → `12주차_CG2Week12.unitypackage` → "Missing signature" 확인 창에서 Import([화면](screenshots/0-import-missing-signature.jpg)). 메뉴 `CG2 Lab → 12주차`에 1-1 ~ 5-2(12개) · 되돌리기 2 · 막혔을 때 2. **막혔을 때 메뉴와 `Answers` 파일은 쓰지 않았다.**

### 1단계 — 절차적 셰이더 (마법진)

- **1-1** `SG_MagicCircle`(Sprite Unlit) · `M_MagicCircle` · 플레이어 발밑 `CG2 Magic Circle` — 속성 6개(Color HDR · RingRadius 0.8 · RingWidth 0.08 · Spokes 8 · Speed 0.785 · PulseSpeed 3), Time → Multiply(× Speed) → Rotate. [원문](measurements/stage1-1.txt)
- **링 (직접, 노드 6개)** Rotate.Out → Polar Coordinates(UV · Length Scale ← Spokes) → Split R → Subtract(R − RingRadius) → Absolute → Smoothstep(0, RingWidth) → One Minus → Alpha. [링 그래프](screenshots/1-1-ring-graph.jpg) → 1-2 검사 18.3% · 0.80 · 마디 0.
- **마디 · 맥동 (직접, 노드 8개)** G × 6.28 → Sine → Step(**Edge 0**) → 링 × Step / Time × PulseSpeed → Sine → Remap(In −1 ~ 1 → Out 0.4 ~ 1) → 링 × 마디 × Remap → Alpha. [최종 그래프](screenshots/1-2-magic-circle-graph-final.jpg) → 1-2 다시 9.0% · 마디 8 · 텍스처 0장.
- **1-3** Play → 측정 #1 45.0°/초 · 2.12초.

### 2단계 — Particle System 기초

- **2-1** `CG2 Particle Lab`(Shape Circle 0.2 · M_FX_Spark · FX). [원문](measurements/stage2-1-lab.txt)
- PDF 표 순서대로 Scene 창 재생을 보며 바꿨다: ① Lifetime 1 · Speed 2 · Size 0.25([화면](screenshots/2-1-1-main-lifetime1-speed2-size025.jpg)) ② Rate 20([화면](screenshots/2-1-2-rate20.jpg)) ③ Lifetime 2 → 다시 1([화면](screenshots/2-1-3-lifetime2.jpg)) ④ Rate 0 · Burst 20(0초) · Looping 끔 — [0.3초](screenshots/2-1-4-burst20-0.3s.jpg) 확 터지고 [1.8초](screenshots/2-1-4-burst20-1.8s-gone.jpg) 끝 → 끝나면 Rate 20 · Lifetime 1 · Burst 없음([화면](screenshots/2-1-5-reset-rate20-lifetime1.jpg)).
- **2-2** 측정 #2 — 내 실험대 = Ⓐ.

### 3단계 — 다층 폭발 (FX_Explosion)

- **3-1** 뼈대: 부모(Duration 1.6 · Looping 끔 · Stop Action Destroy) + Flash · Debris · Smoke. [원문](measurements/stage3-1-skeleton.txt)
- **Flash (직접)** Lifetime 0.12 · Speed 0 · Size 2.4 · FFF2CC · Max 10 · Burst 0초 1개 · Shape 끔 · Size over Lifetime 직선 0.6 → 1.3 · Color over Lifetime 알파 255 → 0. [화면](screenshots/3-1-flash-size-color-over-lifetime.jpg)
- **Debris (직접)** Lifetime 0.35 ~ 0.6 · Speed 6 ~ 10 · Size 0.12 ~ 0.22 · World · Burst 0초 30개 · Circle 0.1 · Speed Modifier 1 → 0.15([곡선](screenshots/3-1-debris-speed-modifier-curve.jpg)) · Size 1 → 0.3([곡선](screenshots/3-1-debris-size-over-lifetime.jpg)) · 색 FFE666 → FF731A(40%) → 660D00 · 알파 255 · 255(60%) · 0([그라디언트](screenshots/3-1-debris-color-over-lifetime.jpg)) · Stretched Billboard · Speed Scale 0.04 · Length Scale 1([Renderer](screenshots/3-1-debris-renderer-stretched.jpg)).
- **Smoke (직접)** Lifetime 1.0 ~ 1.5 · Speed 0.4 ~ 1.0 · Size 0.8 ~ 1.3 · 595452 · 알파 153 · World · Burst 0.05초 8개 · Circle 0.3 · Size 0.5 → 1.6([곡선](screenshots/3-1-smoke-size-over-lifetime.jpg)) · 알파 0 → 255(15%) → 0([그라디언트](screenshots/3-1-smoke-color-over-lifetime.jpg)) · Noise 0.3 · 0.6 · 0.3([화면](screenshots/3-1-smoke-noise.jpg)). 프리팹 저장.
- **3-2** 측정 #3.

### 4단계 — 발사체 꼬리 · 사망 연출

- **Trail Renderer (직접)** Projectile 프리팹 더블클릭 → Add Component → Trail Renderer → Width 0.12 → 0(곡선 오른쪽 끝 점 0) · Time 0.15 · Min Vertex Distance 0.05 · Color FFF299 → FF801A · 알파 0 · Materials Element 0 = M_FX_Trail · Sorting Layer FX · Order in Layer −1 → 저장. [Inspector](screenshots/4-0-projectile-trail-renderer.jpg) · [그라디언트](screenshots/4-0-trail-color-gradient.jpg)
- **4-1** 측정 #4(원래 코드) → **Projectile.cs (직접)** — PDF 25쪽 표대로:

```csharp
// Init — 다시 나올 때: 몸 · 충돌 · 빛을 다시 켜고 지난번 꼬리를 지운다
_retired = false;
if (_sr) _sr.enabled = true;
if (_col) _col.enabled = true;
if (_light) _light.enabled = true;
if (_trail) { _trail.Clear(); _trail.emitting = true; }

// Retire — 사라질 때: 몸 · 충돌 · 빛만 숨긴다 (꼬리만 남은 총알은 맞히지 않는다)
if (_sr) _sr.enabled = false;
if (_col) _col.enabled = false;
if (_light) _light.enabled = false;
_trail.emitting = false;   // 남은 점은 줄어든다
StartCoroutine(ReturnLater(_trail.time));   // time초 뒤 풀에 반환
```

  → 컴파일 오류 0 → Play → 4-1 다시 0발 · 0.18 · 152 ms.
- **EnemyAI 다섯 곳 (직접, PDF 27쪽)** ① `[SerializeField] GameObject deathFx; ParticleSystem _embers;` ② Awake `_embers = GetComponentInChildren<ParticleSystem>(true);` ③ OnEnable `if (_embers != null) _embers.Clear();` ④ OnDeath `if (_embers != null) _embers.Play();` ⑤ Dissolve 끝 `_embers.Stop(); Instantiate(deathFx, transform.position, Quaternion.identity);`
- **4-2** Enemy 프리팹에 Embers(Shape Sprite Renderer · Rate 40 · 위로 0.8 · 처음엔 꺼짐) · deathFx = FX_Explosion → 씬 저장. [원문](measurements/stage4-2-enemy-embers.txt)
- **4-3** 측정 #5.

### 5단계 — 성능 측정 · Web

- **5-1** Stop → Play → 5-1 → Profiler 창(`Window → Analysis → Profiler`가 열림) → **CPU Usage** → 아래 보기 **Hierarchy** → 검색 **CG2 Spawn FX** → GC Alloc 칸 2.6 KB · Time 1.93 ms(폭발 프레임 3502, 마지막 Ⓑ 프레임). PDF #6 ②대로 Stop → Play → 5-1 다시 한 번 더(2.6 KB · 1.86 ms).
- **5-2** 체크포인트 경고 0개 → `File → Build Profiles` → Web 프로필이 이미 **Active**(Switch Platform 필요 없음, [화면](screenshots/5-2-build-profiles-web.jpg)) → **Build And Run** → 저장 이름 `BuildWebWeek12`(`.gitignore`로 저장소에는 올리지 않음). 저장 창의 Save는 직접 눌러야 해서, 빌드와 브라우저 확인은 PDF 33쪽 안내(「빌드가 늦게 끝나면 브라우저 확인은 과제」)대로 이어서 한다.

## 오늘의 질문에 답하기

| 질문 | 답 (이번 실측) |
|---|---|
| ① 텍스처 없이 마법진? | 극좌표(R · G)로 바꾸면 링 · 마디가 식 하나 — 텍스처 **0장** · **45.0°/초** · **2.12초** 맥동 (그림이었다면 60장 ≈ 60 MB) |
| ② Rate와 Burst? | 동시 수 ≈ Rate × Lifetime (**20 · 40**) · Burst는 한 번에 → 한 번에 0 · Max Particles **1000**에서 막힘 |
| ③ 왜 여러 층? | 섬광 0.1초 · 파편 0.5초(2.8유닛) · 연기 1초 — 이어 달려 1초 동안 빈틈이 없다 (31 · 39 · 38 · 22 · 8 · 1개) |
| ④ 다시 꺼낸 총알은? | 꼬리 `Clear()` (안 하면 **5.22유닛** 선 11발) · `emitting = false` 후 time초 뒤 반환(**152 ms**) · 적은 OnEnable에서 불씨를 지운다 |
| ⑤ 폭발 비용은 어디서? | Profiler 이름 `CG2 Spawn FX` · 10개 **1.83 ms (11%)** · 흔한 실수 GC **400 → 2640 B** |

## 과제 기록 — 전투 이펙트 1종

PDF 34쪽 과제(절차적 셰이더 또는 Particle System 하나 이상 · README에 설정값 · Profiler 측정)에 맞춰, 수업에서 직접 만든 **FX_Explosion**(Particle System 세 층)과 **SG_MagicCircle**(절차적 셰이더)의 설정값을 위 1단계 · 3단계에, Profiler 측정을 측정 #6에 적었다.
