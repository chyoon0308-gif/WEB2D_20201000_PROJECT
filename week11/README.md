# 11주차 — Shader Graph 응용 (소멸 연출 · Dissolve)

[← 주차별 목록](../README.md) · [PDF 대조표](pdf-audit.md) · [체크포인트](measurements/checkpoint.txt)

**20201000 윤치혁 · 2026-11-30 · Unity 6000.6.4f1 / URP 17.6 / Metal / Apple M2 Pro**  
Game 뷰 **Full HD (1920×1080) · Play Focused**, Color Space **Linear**. 10주차 `SG_HitFlash`를 복제해 디졸브 그래프 `SG_Dissolve`를 만들었다.

## 요약 3줄

1. 지금 적은 죽자마자 `SetActive(false)` — 죽은 다음 프레임(24 ms)에 **100% → 0%**로 사라졌다. `SG_HitFlash`를 복제한 **SG_Dissolve**에서 `Step(기준값, Simple Noise)`로 픽셀을 남김(1) · 지움(0)으로 갈라 Alpha에 곱하고 **Alpha Clipping**을 켰다 — 진행도 0.5에서 일반 Alpha는 99.9%가 반투명, 디졸브는 남은 픽셀 **100.0%가 원래 색**이다.
2. 무늬 값은 0~1에 고르게 있지 않다 — Remap 전 진행도 0.5에서 **42%**만 남고 0.8부터 0%. PDF대로 Remap (0, 1) → (0.10, 0.70)을 넣자 0.5에서 **71%**, 0.9에서도 12%가 남아 끝까지 타는 과정이 보인다. 경계는 `1 − Smoothstep(0, EdgeWidth, 무늬 − 기준값)`으로 HDR 주황을 섞었다 — 0.3에서 빛나던 픽셀은 0.6에서 **100.0%** 지워진다(띠가 움직인다). 조명 밖 경계는 Intensity 0 **71** → Intensity 3 **177**.
3. `EnemyAI.OnDeath`를 물리 끄기 → 코루틴으로 `_DissolveAmount` 0 → 1(0.8초 · deltaTime) → `pool.Return`으로 바꿨다. 적마다 `.material` 복사본이라 동시에 죽어도 진행도가 섞이지 않고(**0.76 / 0.37 / 0.00 / 0.37**, 공유하면 5/5 → 복사본 1/5), 중복 사망도 1번. 풀만 고치면 죽은 채 나오는 적이 **36마리** — `Health.OnEnable`에서 체력을 되돌리자 66마리를 잡아도 오브젝트 **25개**, 장부 **1 = 1**.

## PDF 제출 기록 — 측정 #1 ~ #6

학번 **20201000** · 이름 **윤치혁** · 측정 일시 **2026-11-30 15:16~16:07 KST** · Game 뷰 **1920×1080**

### 측정 #1 — 지금 적은 어떻게 사라질까 (Console 원문)

```text
[측정] #1 지금 적이 죽는 모습 — 가장 가까운 적 · Health.TakeDamage(최대 체력)
| 죽은 뒤 프레임 | 시간 | 오브젝트 | 그림 안에 남은 픽셀 |
| 0 (죽기 직전) | 0 ms | 켜짐 | 100.0% |
| 1 | 24 ms | 꺼짐 | 0.0% |
| 2 | 39 ms | 꺼짐 | 0.0% |
| 3 | 52 ms | 꺼짐 | 0.0% |
| onDeath 호출 | 1번 | | |
```

한 프레임(24 ms) 만에 100% → 0%. 사라지는 과정이 없다 — `EnemyAI.OnDeath`의 마지막 줄 `gameObject.SetActive(false)`. [원문](measurements/measure1-setactive.txt)

### 1-2 비교 — 같은 0.5인데 왜 다르게 보일까

| 방식 | 남은 픽셀 | 원래 색 그대로 |
|---|---:|---:|
| ⓐ 일반 Alpha | 99.9% | 0.0% |
| ⓑ Alpha Clipping만 | 41.8% | 0.2% |
| ⓒ 디졸브 (Step + Clipping) | 41.8% | **100.0%** |
| ⓓ ⓒ에서 Clipping 끔 | 41.8% | 100.0% |
| ⓒ와 ⓓ 화면 차이 | **0픽셀** | |

![ⓐ ⓑ ⓒ](screenshots/week11_compare_alpha_clip_dissolve.png)

Step이 Alpha를 이미 0 · 1로 만들기 때문에 우리 그래프에서 Clipping은 0픽셀 차이 — 애매한 Alpha를 잘라 내는 안전장치다. [원문](measurements/compare1-2.txt)

### 측정 #2 — 진행도 0.5면 반쯤 사라질까 (Remap 전 → 후)

| 진행도 | 0 | 0.1 | 0.2 | 0.3 | 0.4 | 0.5 | 0.6 | 0.7 | 0.8 | 0.9 | 1.0 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Remap 전 | 100% | 100% | 99% | 94% | 71% | **42%** | 19% | 4% | 0% | 0% | 0% |
| Remap 후 (0.10, 0.70) | 100% | 100% | 99% | 96% | 86% | **71%** | 53% | 37% | 22% | 12% | 4% |

| Remap 전 (0 · 0.3 · 0.5 · 0.7 · 0.9) | Remap 후 |
|---|---|
| ![](screenshots/week11_dissolve_steps_before_remap.png) | ![](screenshots/week11_dissolve_steps_after_remap.png) |

- Remap 전: 0~0.2는 거의 그대로, 0.8부터 이미 0% — 무늬(세 겹 Simple Noise) 값이 가운데에 몰려 있다.
- Remap 후: 0.9에서도 12%가 남아 **마지막까지 타는 과정이 보인다**.
- PDF 값 (0.10, 0.70)을 그대로 썼다. 이 PC에서는 무늬 값이 PDF보다 조금 위로 퍼져 있어(측정 도구 권장값은 Remap 전 (0.20, 0.80)) 진행도 1에서 **4%**가 남는다 — 2-1 검사 마지막 줄 ⚠(4.3%). 게임에서는 진행도 1 직후 풀로 돌아가 꺼지므로 남는 조각은 보이지 않는다(측정 #4).

[Remap 전 원문](measurements/measure2-before-remap.txt) · [Remap 후 원문](measurements/measure2-after-remap.txt)

### 측정 #3 — 경계가 빛나며 움직일까 (Console 원문)

```text
① 두께 — 진행도 0.5 · EdgeColor 주황 Intensity 3 · 횃불 옆
| EdgeWidth | 0 | 0.04 | 0.08 | 0.16 |
| 그림 안에서 빛나는 픽셀 | 0.0% | 6.9% | 15.0% | 31.0% |
| 그림 안에 남은 픽셀 | 58.2% | 58.2% | 58.2% | 58.2% |
② 움직임 — EdgeWidth 0.08
| 진행도 | 0 | 0.3 | 0.6 |
| 빛나는 픽셀 | 0.2% | 7.9% | 15.8% |
| 남은 픽셀 | 75.9% | 72.0% | 46.3% |
| 0.3에서 빛나던 픽셀 → 0.6에서 지워짐 | | | 100.0% |
③ 밝기 — 진행도 0.4 · EdgeWidth 0.08 · 경계 픽셀의 빨강 (0~255)
| 자리 | 몸 (원래) | 주황 I0 | I1 | I2 | I3 |
| 횃불 옆 (밝은 곳) | 107 | 189 | 214 | 231 | 241 |
| 조명 밖 (어두운 곳) | 30 | 71 | 96 | 131 | 177 |
```

![경계가 움직인다 (진행도 0 · 0.3 · 0.6)](screenshots/week11_edge_moves.png)

① 두께만큼 띠가 넓어지고 지우는 양(58.2%)은 그대로 ② 빛나던 곳은 다음 차례에 지워진다 = 띠가 움직인다 ③ Sprite Lit은 Base Color에 조명을 곱한다 — 가장 어두운 자리 기준으로 **Intensity 3**(71 → 177)을 골랐다. [원문](measurements/measure3-edge.txt)

### 측정 #4 — 죽는 순간부터 사라질 때까지 (Console 원문)

```text
| 시점 | 시간 | _DissolveAmount | 그림 안에 남은 픽셀 | 오브젝트 | 물리 |
| 0% 지점 | 17 ms | 0.02 | 100.0% | 켜짐 | 꺼짐 |
| 25% 지점 | 219 ms | 0.27 | 96.8% | 켜짐 | 꺼짐 |
| 50% 지점 | 410 ms | 0.51 | 68.7% | 켜짐 | 꺼짐 |
| 75% 지점 | 592 ms | 0.74 | 30.3% | 켜짐 | 꺼짐 |
| 꺼지기 직전 | 797 ms | 1.00 | 4.4% | 켜짐 | 꺼짐 |
| 꺼짐 (풀로) | 807 ms | 1.00 | — | 꺼짐 | — |
| 판정 | ✓ 사라지는 과정이 보이고, 다 지운 뒤 풀로 돌아갔다 |
```

물리는 죽는 프레임부터 꺼져 있고, 진행도가 게임 시간에 맞춰 오른 뒤 **0.8초 · 1.00**에 꺼지고 풀로 돌아간다. [원문](measurements/measure4-death-dissolve.txt)

### 측정 #5 — 섞이지 않을까? 세 번 맞으면?

| 적 | 한 일 | 진행도 (A가 죽고 0.6초 뒤) |
|---|---|---:|
| A | 0초에 처치 | 0.76 |
| B | 0.3초에 처치 | 0.37 |
| C | 그대로 | 0.00 |
| D | 0.3초에 한 프레임 세 번 처치 | 0.37 |
| 머티리얼 | 서로 다른 4개 (M_Dissolve (Instance)) | |

D의 onDeath **1번** ✓ · 오른 점수 **+30** = 10 × 3 ✓ · 머티리얼을 함께 쓰면 바뀐 스프라이트 **5 / 5**, 각자 복사본 **1 / 5**. [원문](measurements/measure5-many.txt)

### 측정 #6 — 죽은 적은 어디로 가나 (풀 장부)

| 상태 | 처치 | 만들어진 오브젝트 | 사용 중 = 실제? | 죽은 채 나온 적 |
|---|---:|---:|---|---:|
| EnemyAI만 고침 (Return) | 32에서 막힘 | 39 | **37 ≠ 1** | **36마리** ⚠ |
| 둘 다 (Return + Health.OnEnable) | 66 | **25** 그대로 | **1 = 1** ✓ | 0마리 |

풀에 돌려줘도 `Health._dead`가 true 그대로면 움직이지도 · 죽지도 않는 슬라임이 쌓인다 — 풀을 쓰면 돌려주기(Return)와 새것처럼 되돌리기(OnEnable)를 함께 한다. [EnemyAI만](measurements/measure6-pool-enemyai-only.txt) · [Health까지](measurements/measure6-pool-with-health.txt)

## 그림 — 소멸 전 · 중 · 후 (측정 #4 캡처)

![맞은 순간(10주차 플래시) · 25% · 50% · 75% · 끝](screenshots/week11_death_frames.png)

`Assets/CG2Week11/Captures/week11_death_frames.png` — 맞은 순간(10주차 플래시 그대로) 다음부터 25% · 50% · 75% · 끝.

## Shader Graph 창 — SG_Dissolve

![SG_Dissolve 최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg)

- **남김 · 지움 (Alpha 쪽)**: UV → Simple Noise(UV · Scale ← NoiseScale) → Step In · DissolveAmount → **Remap** (In Min Max (0, 1) · Out Min Max (0.10, 0.70)) → Step Edge → Multiply A · Sample Texture 2D A → Multiply B → **Alpha** · Graph Settings **Alpha Clipping ✓** (Clip Threshold 0.5)
- **빛나는 경계 (Base Color 쪽)**: Simple Noise − Remap Out (**Subtract**) → **Smoothstep** In (Edge1 0 · Edge2 ← EdgeWidth) → **One Minus** → 새 **Lerp** T · A ← 10주차 Lerp Out · B ← EdgeColor → **Base Color**
- Blackboard: 10주차 4개(MainTex · FlashColor · FlashAmount · NormalMap) + **DissolveAmount**(Slider 0~1 · 0) · **NoiseScale**(40) · **EdgeWidth**(Slider 0~0.3 · 0.08) · **EdgeColor**(HDR · (1, 0.42, 0.08))

## 고른 스타일과 값 — 과제

| 스타일 | NoiseScale | EdgeWidth | EdgeColor · Intensity |
|---|---:|---:|---|
| **화염 (고름 = 지금 M_Dissolve)** | 40 | 0.08 | 주황 (1, 0.42, 0.08) · **3** |
| 마법 | 80 | 0.15 | 보라 (0.55, 0.2, 1) · 3 |
| 재 | 120 | 0.03 | 연주황 (1, 0.85, 0.6) · 3 |

![지금 · 화염 · 마법 · 재](screenshots/week11_styles.png)

**고른 이유 (#3 ③)**: 이 게임은 횃불 · 가로등 밖이 어둡다. 경계 색은 가장 어두운 자리를 기준으로 정해야 한다 — 조명 밖에서 Intensity 0은 **71**로 몸 색과 잘 구분되지 않고, Intensity 3에서 **177**로 올라 어두운 곳에서도 타는 띠가 보인다. 화염(주황 · 0.08)은 슬라임의 초록과 보색에 가깝고, 0.8초 동안 띠가 또렷하게 움직인다. 그래프는 하나이므로 다른 적 종류는 M_Dissolve를 복제해 값만 바꾸면 된다(셰이더가 같아 SRP Batcher가 묶는다).

## 단계별 실습 기록

### 패키지 임포트

10주차 완료 상태에서 `File → Save`(Ctrl+S) → `Assets → Import Asset Package...`(Unity 6.6 메뉴 이름) → `11주차_CG2Week11.unitypackage` → ["Missing signature" 창](screenshots/0-import-missing-signature.jpg)에서 Import. `CG2 Lab → 11주차` 메뉴 **11개 + 되돌리기 2개 + 막혔을 때 2개**를 확인했다. 막혔을 때 메뉴(정답 그래프 · 정답 코드)는 쓰지 않았다.

### 1단계 — Dissolve 원리

- **1-1** Play → 측정 #1 → Stop
- **1-2** 비교 (위 표)

### 2단계 — 기본 Dissolve 셰이더

- **(직접)** `Assets/CG2Week11` 아래 **Shaders** 폴더 생성 → `CG2Week10/Shaders`의 **SG_HitFlash** 선택 → Ctrl+D(Edit → Duplicate) → 이름 **SG_Dissolve** → 새 Shaders 폴더로 옮김 → 더블클릭 → Graph Settings → **Alpha Clipping ✓** ([화면](screenshots/2-0-graph-settings-alpha-clipping.jpg)) — Fragment에 Alpha Clip Threshold 0.5 블록이 생겼다. 원본 SG_HitFlash는 고치지 않았다.
- **(직접)** Blackboard + → Float **DissolveAmount** (`_DissolveAmount` · Slider 0~1 · 0, [화면](screenshots/2-0-dissolveamount-slider.jpg)) · Float **NoiseScale** (`_NoiseScale` · 40, [화면](screenshots/2-0-noisescale-40.jpg)) → Spacebar로 **UV · Simple Noise · Step · Multiply** → 연결 → Save Asset ([2단계 그래프](screenshots/2-0-shader-graph-step2.jpg))
- **2-1** 디졸브 그래프 검사 → 13줄 모두 ✓ (진행도 0 → 100.0% · 0.5 → 41.8% · 1 → 0.0%) ([원문](measurements/stage2-1-graph.txt))
- **(직접)** `Assets/CG2Week11` 아래 **Materials** 폴더 → `CG2Week10/Materials`의 **M_HitFlash** 선택 → Ctrl+D → 이름 **M_Dissolve** → 새 폴더로 옮김 → Inspector Shader = `Shader Graphs/SG_Dissolve` (FlashColor Intensity 2 그대로 (4, 4, 4)) → DissolveAmount 0 → 1 밀어 보기 ([0.5에서 미리보기 공이 구멍 나며 사라짐](screenshots/2-0-m-dissolve-slider-0.5.jpg)) → 0으로
- **2-2** 측정 #2 (Remap 전) → **(직접)** Spacebar → **Remap** · In ← DissolveAmount · In Min Max **(0, 1)** (기본값 −1 → 0) · Out Min Max **(0.10, 0.70)** · Remap Out → Step Edge → Save Asset ([Remap 그래프](screenshots/2-2-shader-graph-remap.jpg)) → **2-2 다시** (위 표)

### 3단계 — 경계 발광

- **(직접)** Blackboard + → Float **EdgeWidth** (`_EdgeWidth` · Slider 0~0.3 · 0.08, [화면](screenshots/3-0-edgewidth-slider.jpg)) · Color **EdgeColor** (`_EdgeColor` · Mode HDR · (1, 0.42, 0.08), [화면](screenshots/3-0-edgecolor-hdr-orange.jpg)) → **Subtract · Smoothstep · One Minus · Lerp(새것)** → 연결 → 새 Lerp Out → Base Color → Save Asset ([최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg))
- **2-1 다시** → 14줄 ✓ (`_EdgeWidth` 있음 · `_EdgeColor` HDR) + 진행도 1 → 4.3% ⚠ (Remap (0.10, 0.70) 때문 — 위 측정 #2 설명) ([원문](measurements/stage3-2-1-graph-edge.txt))
- **3-1** Play → 측정 #3 → Stop → **(직접)** M_Dissolve EdgeColor 칸 → **Intensity 3** ([HDR 창](screenshots/3-1-edgecolor-intensity-3.jpg), 저장값 (8, 3.36, 0.64)) → Project 창에서 다른 것을 클릭 ([Inspector](screenshots/3-1-m-dissolve-inspector.jpg))

### 4단계 — 사망 이벤트 연동

- **4-1** 적에 M_Dissolve 적용 → Enemy 프리팹 1 · 씬의 적 0 (플레이어는 M_HitFlash 그대로) → `File → Save`
- **(직접)** `Assets/StarterProject/Scripts/EnemyAI.cs` — PDF 26쪽 코드 그대로 ([diff 원문](measurements/enemyai-health-diff.txt)):

```diff
+using System.Collections;
 using UnityEngine;
 ...
     [SerializeField] int expDrop = 10;
+    [SerializeField] float dissolveDuration = 0.8f;
+    Material _mat; ObjectPool _pool;
+    static readonly int DID =
+        Shader.PropertyToID("_DissolveAmount");
 ...
         if (_health != null) _health.onDeath.AddListener(OnDeath);
+        _mat  = _sr.material;   // 복사본 (HitReceiver와 같은 것)
+        _pool = GetComponentInParent<ObjectPool>();
     }
+
+    void OnEnable() {   // 풀에서 다시 나올 때
+        if (_mat) _mat.SetFloat(DID, 0f);
+        if (_rb)  _rb.simulated = true; }
+    void OnDestroy() { if (_mat) Destroy(_mat); }
 ...
-    void OnDeath()
-    {
-        _rb.linearVelocity = Vector2.zero;
-        GameManager.Instance?.AddExp(expDrop);
-        gameObject.SetActive(false);
-    }
+    void OnDeath() {
+        _rb.linearVelocity = Vector2.zero;
+        _rb.simulated = false;   // 물리 끄기
+        GameManager.Instance?.AddExp(expDrop);
+        StartCoroutine(Dissolve());
+    }
+    IEnumerator Dissolve() {
+        for (float t = 0; t < dissolveDuration;
+             t += Time.deltaTime) {
+            _mat.SetFloat(DID, t / dissolveDuration);
+            yield return null; }
+        _mat.SetFloat(DID, 1f);
+        if (_pool) _pool.Return(gameObject);
+        else gameObject.SetActive(false); }
```

- Assets → Refresh → 컴파일 오류 0 → **4-2** Play → 측정 #4

### 5단계 — 여러 마리 · 예외 처리

- **5-1** 측정 #5 · **5-2** 측정 #6 (EnemyAI만 고친 상태 → 죽은 채 나온 적 36마리 ⚠)
- **(직접)** `Assets/StarterProject/Scripts/Health.cs` — PDF 31쪽 한 줄:

```diff
     void Awake(){_hp=maxHp;}
+    void OnEnable(){_hp=maxHp;_dead=false;}   // 풀에서 다시 나오면 새 적이다
```

- Refresh → Play → **5-2 다시** → ✓ 장부와 실제가 같고 적이 계속 나온다

### 6단계 — 최종 시각화 · Web

- **6-1** 스타일 비교 (위 표)
- **6-2** 체크포인트 — **경고 0개**:

```text
[검증] 6-2 체크포인트 — 몬스터 사망에 맞춰 디졸브가 0 → 1로 바뀌고, 여러 마리가 서로 섞이지 않는가?
        [그래프]   ✓ SG_Dissolve 컴파일  ✓ Alpha Clipping  ✓ 경계 속성
        [머티리얼] ✓ M_Dissolve → SG_Dissolve  ✓ FlashColor Intensity 2  ✓ EdgeColor Intensity 3
        [적용]     ✓ Enemy 프리팹 = M_Dissolve
        [코드]     ✓ 사망 → 코루틴으로 _DissolveAmount  ✓ 죽으면 물리 끄기  ✓ 풀 반환  ✓ Health 초기화
        [측정]     ✓ #4 사망 → 0 → 1 → 풀  ✓ #5 중복 사망 1번  ✓ #5 복사본은 한 마리만 바뀐다  ✓ #6 풀 장부 = 실제
        [Web]      ℹ Web 빌드 모듈 설치됨  ✓ 셰이더는 프리팹이 참조하므로 빌드에 들어간다
        ✓ 경고 0개
```

- **Web 빌드** — `File → Build Profiles` → Web 프로필이 이미 **Active**(Switch Platform 필요 없음, [화면](screenshots/6-2-build-profiles-web.jpg)) → **Build And Run** → 저장 창의 기본 이름 그대로 프로젝트 폴더의 `BuildWebWeek02`에 덮어써 빌드됐다(2026-11-30 17:36 · `.gitignore`로 저장소에는 올리지 않음). 12주차 빌드 `BuildWebWeek12`에 11주차 디졸브도 함께 들어 있다

## 오늘의 질문에 답하기

| 질문 | 답 (이번 실측) |
|---|---|
| ① 지금 어떻게 사라지나? | 다음 프레임(**24 ms**)에 100% → 0% — `SetActive(false)`를 바로 부른다 |
| ② 투명 · 잘라 내기 · 디졸브? | 99.9% 반투명 · 41.8% 반투명(원래 색 0.2%) · 41.8% **원래 색 100.0%** — Step 디졸브에서 Clipping 차이 **0픽셀** |
| ③ 0.5면 반? | **42%** — 무늬 값이 가운데에 몰림 · Remap (0.10, 0.70)으로 **71%**, 0.9에서도 12% 남아 끝까지 탄다 |
| ④ 경계는 어떻게? | 무늬 − 기준값이 0 근처 · 빛나던 픽셀 **100.0%**가 다음에 지워진다 · 어두우면 Intensity 3 (71 → 177) |
| ⑤ 섞이지 않으려면? 죽은 적은? | 각자 복사본 (5/5 → **1/5**) · 다 탄 뒤 Return · Health를 OnEnable에서 되돌림 (죽은 채 나온 적 36 → **0**) |
