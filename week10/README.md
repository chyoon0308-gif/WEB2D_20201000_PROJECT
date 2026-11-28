# 10주차 — Shader Graph 기초 (피격 효과)

[← 주차별 목록](../README.md) · [PDF 대조표](pdf-audit.md) · [체크포인트](measurements/checkpoint.txt)

**20201000 윤치혁 · 2026-11-28 · Unity 6000.6.4f1 / URP 17.6 / Metal / Apple M2 Pro**  
Game 뷰 **Full HD (1920×1080) · Play Focused**, Color Space **Linear**. 9주차는 실습이 없어 8주차 다음이 10주차다.

## 요약 3줄

1. 기존 피격 플래시는 `SpriteRenderer.color`를 흰색 (1, 1, 1)으로 바꿨다 — color는 **곱하는 색**이라 화면이 **0.0%** 바뀌었다. Sprite Lit Shader Graph `SG_HitFlash`에서 `Lerp(그림, FlashColor, FlashAmount)`로 섞자 같은 `OnHit()` 신호로 그림의 **100.0%** 가 바뀌었다 (평균 밝기 89 → 243).
2. 셰이더는 Linear 값으로 lerp를 정확히 계산한다 (측정 #2 차이 **0.000 ~ 0.001**). Sprite Lit은 Base Color에 조명을 곱하므로 흰색 플래시도 조명 밖에서는 **96**(회색) — FlashColor를 **HDR Intensity 2** (4, 4, 4)로 하자 세 자리 모두 **255**가 됐다. 노멀 맵을 Normal 블록에 이어 7주차 입체감 **20.6 → 20.6**을 지켰다.
3. 맞은 적만 하얗게 하려고 URP 권장대로 `.material` **복사본 + OnDestroy에서 Destroy** 를 썼다 — 적 20마리 모두 복제(ⓔ)는 공유(ⓑ)와 DrawCalls **34** · SetPass **22**가 같고 머티리얼만 **+20**. 플래시는 `Time.unscaledDeltaTime`이라 게임이 멈춰도 약 **125 ms**에 0으로 돌아온다.

## PDF 제출 기록표 — 측정 #1 · #3 · #5 · #6

학번 **20201000** · 이름 **윤치혁** · 측정 일시 **2026-11-28 16:03~16:21 KST** · Game 뷰 **1920×1080**

### 측정 #1 — 지금의 피격 플래시 (Console 원문)

```text
[측정] #1 지금의 피격 플래시 — 가장 가까운 적 · HitReceiver.OnHit() 호출 · 게임 정지
| 항목 | 맞기 전 | 맞은 직후 |
|---|---|---|
| SpriteRenderer.color | (1, 1, 1) | (1, 1, 1) |
| 그림 안 평균 밝기 (0~255) | 74 | 74 |
| 그림 안에서 30 이상 바뀐 픽셀 | — | **0.0%** |
```

화면 색 = 그림 색 × SpriteRenderer.color — 흰색 (1, 1, 1)을 곱하면 그대로다. 평균 밝기는 PDF(136)와 다르다: 가장 가까운 적 그림 · 그 자리 조명이 다르기 때문이고, 바뀐 픽셀 **0.0%** 는 같다. [원문](measurements/measure1-color-flash.txt)

### 측정 #3 — 어두운 곳의 플래시 (Console 원문)

```text
[측정] #3 어두운 곳의 플래시 — 측정용 적 그림 3곳 · FlashAmount 1 · 그림 안 평균 밝기 (0~255)
| 자리 | 플래시 없음 | 흰색 (Intensity 0) | Intensity 1 | Intensity 2 |
|---|---|---|---|---|
| 횃불 옆 (밝은 곳) | 144 | 251 | 255 | **255** |
| 기둥 그늘 | 79 | 156 | 255 | **255** |
| 조명 밖 (어두운 곳) | 46 | 96 | 193 | **255** |
```

조명 밖 흰색 플래시 **96**(회색) → Intensity 1 **193** → Intensity 2 **255**. Intensity 한 칸 = 2배 밝다 (0 → (1,1,1), 1 → (2,2,2), 2 → (4,4,4)). [원문](measurements/measure3-dark-flash.txt)

### 측정 #5 — 피격 신호 → GPU 플래시 (Console 원문)

```text
[측정] #5 피격 신호 → GPU 플래시 — 가장 가까운 적 · HitReceiver.OnHit()
| 항목 | 값 |
|---|---|
| 신호 직후 _FlashAmount | 1.00 |
| 그림 안 평균 밝기 맞기 전 → 직후 | 89 → 243 |
| 그림 안에서 30 이상 바뀐 픽셀 | **100.0%** (측정 #1: 0.0%) |
| 게임이 멈춘 상태에서 0으로 돌아오기까지 | 약 125 ms · 69프레임 (프레임 수는 PC 속도에 따라 다르다) |
| 프레임마다 _FlashAmount | 0.98 → 0.96 → 0.95 → 0.93 → 0.92 → 0.90 → 0.89 → 0.87 → 0.85 → 0.84 → 0.83 → 0.82 |
```

같은 `OnHit()` 신호인데 **0.0% → 100.0%**. 스크립트는 숫자 하나(`_FlashAmount`)만 바꾸고, 수천 픽셀을 섞는 일은 GPU가 한다. 게임이 멈춘 채로도 약 125 ms(flashDuration 0.12 · unscaledDeltaTime)에 0으로 돌아왔다. [원문](measurements/measure5-hit-signal.txt)

### 측정 #6 — 적 20마리 · 값 넣는 방법별 비용 (Console 원문)

```text
[측정] #6 적 20마리 — 값 넣는 방법별 비용 · 방향 있는 조명 끔 · 게임 정지
| 방법 | DrawCalls | SetPass | SRP Batcher 호출 | 새로 생긴 머티리얼 |
|---|---|---|---|---|
| ⓐ Sprite-Lit-Default 공유 | 34 | 23 | 0 | 0 |
| ⓑ M_HitFlash 공유 | 34 | 22 | 0 | 0 |
| ⓒ 한 마리만 피격 중 (MaterialPropertyBlock) | 34 | 24 | 0 | 0 |
| ⓓ 20마리 모두 MaterialPropertyBlock | 15 | 23 | 0 | 0 |
| ⓔ 20마리 모두 .material 복제 | 34 | 22 | 0 | 20 |
```

- ⓑ와 ⓔ가 같다 (**34 · 22**) — 머티리얼이 달라도 셰이더가 같으면 비용이 같고, 대가는 복사본 **20개**(UnityPerMaterial 버퍼 20개) → `OnDestroy`에서 지운다.
- ⓓ는 DrawCalls 34 → **15**로 좋아 보이지만, MPB를 쓴 물체는 SRP Batcher에서 빠진다(공식 문서). ⓒ 한 마리만 MPB여도 SetPass **+2** (22 → 24) — PDF와 같은 방향이다.
- 이 PC(Mac · Metal 에디터)에서는 `SRP Batcher 호출` 칸(UnityStats.srpBatcherDrawCalls)이 모든 줄에서 **0**으로 나왔다. 프로젝트의 URP 에셋은 SRP Batcher가 켜져 있다(`m_UseSRPBatcher: 1`). PDF의 23 → 3 비교는 이 칸으로 재현하지 못했고, 값을 바꾸지 않고 그대로 기록했다.

[원문](measurements/measure6-cost.txt)

## 그림 — 맞기 전 · 맞은 직후 (측정 #5 캡처)

![맞기 전 · 맞은 직후](screenshots/week10_hit_before_after.png)

`Assets/CG2Week10/Captures/week10_hit_before_after.png` — 왼쪽 맞기 전, 오른쪽 `OnHit()` 직후.

## Shader Graph 창 — SG_HitFlash

![SG_HitFlash 최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg)

Blackboard `MainTex` · `FlashColor`(HDR) · `FlashAmount`(Slider 0~1) · `NormalMap`(Normal Map). 연결: MainTex → Sample Texture 2D → RGBA → Lerp A · FlashColor → B · FlashAmount → T · Lerp Out → **Base Color** · A → **Alpha** · NormalMap → Sample Texture 2D(Type Normal) → RGBA → **Normal (Tangent Space)**.

## 짧은 GIF — 실제 전투에서 피격 플래시

Play 중 WASD로 적에게 다가가 쏘며 확인했다 (약 9.5초, 직접 플레이 · macOS 화면 기록 → Game 뷰만 잘라 GIF 변환). 총알에 맞은 적과 공격받은 플레이어가 순간 하얗게 번쩍이고 0.12초 뒤 원래 색으로 돌아온다.

![피격 플래시 GIF](screenshots/week10_hit_flash.gif)

## 단계별 실습 기록

### 패키지 임포트

8주차 완료 상태에서 `File → Save`(Ctrl+S) → `Assets → Import Asset Package...`(Unity 6.6에서 PDF의 Import Package → Custom Package 메뉴 이름) → `10주차_CG2Week10.unitypackage`. ["Missing signature" 창](screenshots/0-import-missing-signature.jpg)은 PDF 안내대로 Import했다. `CG2 Lab → 10주차` 메뉴 **11개 + 되돌리기 2개 + 막혔을 때 2개**와 컴파일 오류 0개를 확인했다. 막혔을 때 메뉴는 쓰지 않았다.

### 1단계 — 그래프 만들기

- **1-1** Play → 측정 #1 (위 표) → Stop
- **(직접)** `Assets/CG2Week10` 아래 **Shaders** 폴더 → 우클릭 → `Create → Shader Graph → URP → Sprite Lit Shader Graph` → 이름 **SG_HitFlash** → 더블클릭으로 Shader Graph 창
- **1-2** 그래프 검사 → 파일 ✓ · Graph Settings Material **Sprite Lit** ✓ · 컴파일 정상 ✓ · 셰이더 이름 `Shader Graphs/SG_HitFlash` ([원문](measurements/stage1-2-graph.txt))

### 2단계 — Lerp 노드망

- **(직접) Blackboard 속성 3개** — 오른쪽 위 **+** → 종류 → 이름:

| 종류 | Name | Reference | Node Settings |
|---|---|---|---|
| Texture2D | MainTex | `_MainTex` | — ([화면](screenshots/1-3-maintex-reference.jpg)) |
| Color | FlashColor | `_FlashColor` | Default Value **흰색** (검정 → Hexadecimal FFFFFF, [화면](screenshots/1-3-flashcolor-default-white.jpg)) |
| Float | FlashAmount | `_FlashAmount` | Mode **Slider** · Min 0 · Max 1 · Default 0 ([화면](screenshots/1-3-blackboard-flashamount-slider.jpg)) |

- **(직접) 노드 연결** — 작업 공간에서 Spacebar → `Sample Texture 2D`, `Lerp` 추가 · 속성 3개를 Blackboard에서 끌어다 놓기 · 연결 여섯 개: MainTex → Texture · RGBA → A · FlashColor → B · FlashAmount → T · Out → Base Color · A → Alpha → 툴바 **Save Asset**. Lerp 포트가 A(4) · B(4) · T(4)로 바뀌었다. [2단계 그래프](screenshots/2-0-shader-graph-step2.jpg)
- **2-1** 속성 검사 → `_MainTex` ✓ · `_FlashAmount` Range 0~1 · 기본 0 ✓ · `_FlashColor` ✓ · 플래시 색 Mode Default ℹ · `_NormalMap` 없음 ℹ (2단계만 마친 상태 = PDF와 같다, [원문](measurements/stage2-1-properties.txt))
- **2-2** Play → 측정 #2 — Lerp 계산:

| FlashAmount (T) | 화면 값 | 측정 (Linear) | Lerp 계산 | 차이 |
|---:|---:|---:|---:|---:|
| 0.00 | 133 | 0.350 | 0.350 | 0.000 |
| 0.25 | 184 | 0.513 | 0.512 | 0.000 |
| 0.50 | **213** | 0.675 | 0.675 | +0.001 |
| 0.75 | 236 | 0.837 | 0.837 | 0.000 |
| 1.00 | 255 | 1.000 | 1.000 | 0.000 |

T 0 = 원래 그림 (기본과 밝기 차 0.0 ✓) · 그림 바깥 칠해진 비율 0.0% ✓ (Alpha 연결). 화면 값 133과 255의 가운데는 194인데 T 0.5의 화면은 **213** — 셰이더는 Linear 값으로 섞고(0.350 ~ 1.000의 정확한 중간 0.675) 화면은 그 결과를 sRGB로 바꾼다. [원문](measurements/measure2-lerp.txt)

### 3단계 — White Flash 완성 (HDR · 노멀 맵)

- **3-1** Play 중 → 측정 #3 (위 표) → Stop
- **(직접)** ① FlashColor → Node Settings → Mode = **HDR** ([화면](screenshots/3-0-flashcolor-mode-hdr.jpg)) ② **+** → Texture2D **NormalMap** · Mode **Normal Map** ([화면](screenshots/3-0-normalmap-mode-normal-map.jpg)) ③ Spacebar → Sample Texture 2D 하나 더 → Type = **Normal** ④ NormalMap을 작업 공간에 끌어다 Texture(T2)에 연결 ⑤ RGBA → Fragment **Normal (Tangent Space)** → Save Asset ([최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg))
- **2-1 다시** → 다섯 줄 모두 ✓ (Mode HDR · `_NormalMap` 있음, 셰이더 속성 `_MainTex, _FlashColor, _FlashAmount, _NormalMap`) ([원문](measurements/stage3-2-1-properties-hdr-normal.txt))

### 그래프가 만든 코드 보기

SG_HitFlash 한 번 클릭 → [Inspector](screenshots/2-0-sg-hitflash-inspector-srp-compatible.jpg)(SRP Batcher **compatible** · 속성 `_MainTex` · `_FlashColor` · `_FlashAmount` · `_NormalMap`) → **View Generated Shader**. `SurfaceDescriptionFunction` 안에서 PDF와 같은 줄을 찾았다 ([발췌](measurements/generated-shader-excerpt.txt), 코드는 직접 고치지 않음):

```hlsl
CBUFFER_START(UnityPerMaterial)
    float4 _MainTex_TexelSize; float4 _FlashColor; float _FlashAmount; float4 _NormalMap_TexelSize;
CBUFFER_END
void Unity_Lerp_float4(float4 A, float4 B, float4 T, out float4 Out) { Out = lerp(A, B, T); }
Unity_Lerp_float4(tex, flash, amt.xxxx, mixed);   // 자동 변수 이름만 줄임
surface.BaseColor = mixed.xyz;
surface.NormalTS  = normal.xyz;
surface.Alpha     = tex.a;
```

### 4단계 — 머티리얼 연결

- **(직접)** `Assets/CG2Week10` 아래 **Materials** 폴더 → SG_HitFlash 선택 → 우클릭 → `Create → Material` → 이름 **M_HitFlash** (셰이더가 자동으로 `Shader Graphs/SG_HitFlash`). 선택한 셰이더가 있는 Shaders 폴더에 만들어져서 Materials 폴더로 끌어 옮겼다.
- Flash Color → HDR Color 창 흰색(255, 255, 255) · **Intensity 2** ([화면](screenshots/4-1-hdr-color-intensity-2.jpg)) · Flash Amount **0** 그대로 ([Inspector](screenshots/4-1-m-hitflash-inspector.jpg))
- **4-1** 머티리얼 검사 → 파일 ✓ · Shader ✓ · Flash Color **(4, 4, 4) · Intensity 2** ✓ · Flash Amount 0 ✓ ([원문](measurements/stage4-1-material.txt))
- **4-2** 적 · 플레이어에 적용 → Enemy 프리팹 1 · 씬의 Player · Enemy 1 ([원문](measurements/stage4-2-apply.txt))
- Stop 상태에서 M_HitFlash **Flash Amount 0 → 1** — 슬라이더 하나에 모두가 하얘진다 → 다시 **0**으로 되돌림 → 4-1 다시 Flash Amount 0 ✓ ([원문](measurements/stage4-2-after-slider-4-1.txt))

| Flash Amount 0 | Flash Amount 1 |
|---|---|
| ![](screenshots/4-2-flash-amount-0-scene.jpg) | ![](screenshots/4-2-flash-amount-1-scene.jpg) |

- **4-3** Play → 측정 #4 — 바꾸기 전후:

| 머티리얼 | DrawCalls | SetPass | 노멀 맵 반응 (7주차 입체감 점수) |
|---|---:|---:|---:|
| Sprite-Lit-Default (전) | 55 | 107 | 20.6 |
| M_HitFlash (후) | 55 | 107 | **20.6** |

비용도 노멀 맵 반응도 그대로 — 모두 머티리얼 하나를 함께 쓰고, 노멀 맵을 Normal 블록에 이었기 때문이다. [원문](measurements/measure4-material-swap.txt)

### 5단계 — 스크립트 연동 · 비용

- **(직접)** `Assets/StarterProject/Scripts/HitReceiver.cs`를 PDF의 ①~⑤대로 고쳤다 (막혔을 때 메뉴 사용 안 함, [diff 원문](measurements/hitreceiver-diff.txt)):

```diff
 // ① 필드 — 플래시 색은 머티리얼이 갖는다
-    [SerializeField] Color flashColor = Color.white;
-    static readonly int CID = Shader.PropertyToID("_FlashColor");
+    Material _mat;
 // ② Awake — 복사본을 한 번만 받는다
         _sr = GetComponent<SpriteRenderer>();
+        _mat = _sr.material;
 // ③ 코루틴 — 색 바꾸기 → _FlashAmount 1 → 0
-        var original = _sr.color;
-        _sr.color = flashColor;
-        yield return new WaitForSeconds(flashDuration);
-        _sr.color = original;
+        for (float t = 0; t < flashDuration; t += Time.unscaledDeltaTime)
+        { SetFlashAmount(1f - t / flashDuration); yield return null; }
+        SetFlashAmount(0f);
 // ④ SetFlashAmount — 복사본에 숫자 하나만
-        var mat = _sr.material;
-        mat.SetFloat(AID, Mathf.Clamp01(v));
-        mat.SetColor(CID, flashColor);
+        if (_mat != null) _mat.SetFloat(AID, Mathf.Clamp01(v));
 // ⑤ 새로 — 지우기 · 되돌리기
+    void OnDestroy() { if (_mat != null) Destroy(_mat); }
+    void OnDisable() => SetFlashAmount(0f);
```

- **5-1** Play → 측정 #5 (위 표, 캡처 `week10_hit_before_after.png`)
- **5-2** Play → 측정 #6 (위 표)
- Stop → `File → Save` → **5-3 체크포인트**:

```text
[검증] 10주차 체크포인트 — 경고 0개
        [그래프]   ✓ SG_HitFlash 컴파일  ✓ _MainTex · _FlashAmount · _FlashColor
        [머티리얼] ✓ M_HitFlash  ✓ Flash Color Intensity 2
        [적용]     ✓ Enemy 프리팹  ✓ Player
        [스크립트] ✓ HitReceiver → _FlashAmount  ✓ 머티리얼 복사본 · OnDestroy에서 지움
        [측정]     ✓ #1  ✓ #2  ✓ #3  ✓ #4  ✓ #5  ✓ #6
                   ✓ 피격 신호 → 그림 100.0% 변화 (전: 0.0%)
                   ✓ 게임이 멈춰도 플래시가 0으로 돌아온다
                   ✓ 노멀 맵 유지 20.6 → 20.6
        체크포인트: 인게임 스크립트의 트리거 신호에 의해 GPU 단에서 실시간으로 흰색 깜빡임 피격 연출이 수행되는가?
```

## 오늘의 질문에 답하기

| 질문 | 답 (이번 실측) |
|---|---|
| ① 왜 안 보였나? | color는 곱하는 색 — 흰색 (1, 1, 1)을 곱하면 그대로 (**0.0%**) |
| ② 일 나누기? | 스크립트는 `_FlashAmount` 숫자 하나, GPU는 픽셀마다 Lerp (**100.0%**) |
| ③ 어두운 곳 회색? | Sprite Lit은 Base Color × 조명 — 조명 밖 **96** → HDR Intensity 2로 **255** |
| ④ 적마다 다른 값? | URP: `.material` 복사본 + `OnDestroy`에서 `Destroy` — 비용은 공유와 같다 (ⓑ = ⓔ 34 · 22, 머티리얼 +20) |
| ⑤ 그래프는 무엇이 되나? | HLSL 코드 — 노드는 함수(`Unity_Lerp_float4`), 속성은 `UnityPerMaterial` 상수 버퍼, 픽셀마다 실행 |
