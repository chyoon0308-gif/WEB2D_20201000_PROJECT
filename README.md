# 컴퓨터그래픽스(2) — 주차별 실습

**20201000 윤치혁** · 2026학년도 2학기 · 담당교수 최도현
**12주차 + 기말보고서 완료 (9주차는 실습 없음 · 13주차 Bloom은 12주차 PDF에서 「진도상 패스」)**
최종 정리: 2026-12-17

주차 폴더를 클릭하면 실습 내용, 측정표, 스크린샷, PDF 대조표를 볼 수 있습니다.

| 폴더 | 수업 내용 | 진행 상태 | 결과 |
|---|---|---|---|
| [week01](week01/) | 수업 소개·진행 방식 | 자료 확인 | [소개](week01/README.md) |
| [week02](week02/) | 2D 프로젝트 준비·웹 빌드·PPU | ✅ 완료 | [실습 기록](week02/README.md) · [PDF 대조](week02/pdf-audit.md) |
| [week03](week03/) | Batching·Sprite Atlas | ✅ 완료 | [실측·분석](week03/README.md) · [PDF 대조](week03/pdf-audit.md) |
| [week04](week04/) | Tilemap 렌더링 최적화 | ✅ 완료 | [6조건 측정](week04/README.md) · [PDF 대조](week04/pdf-audit.md) |
| [week05](week05/) | 카메라·UI·AI 에셋·브라우저 성능 | ✅ 완료 | [실측·분석](week05/README.md) · [PDF 대조](week05/pdf-audit.md) |
| [week06](week06/) | 색 공간·팔레트·한글 UI·아트 가이드 | ✅ 완료 | [실측·화면](week06/README.md) · [PDF 대조](week06/pdf-audit.md) |
| [week07](week07/) | Normal Map·2D 입체감 | ✅ 완료 | [실측·화면](week07/README.md) · [PDF 대조](week07/pdf-audit.md) |
| [week08](week08/) | 2D 라이트와 그림자 | ✅ 완료 | [실측·화면](week08/README.md) · [PDF 대조](week08/pdf-audit.md) |
| 9주차 | — | 실습 없음 | — |
| [week10](week10/) | Shader Graph 기초·피격 효과 | ✅ 완료 | [실측·화면](week10/README.md) · [PDF 대조](week10/pdf-audit.md) |
| [week11](week11/) | Shader Graph 응용·소멸 연출(Dissolve) | ✅ 완료 | [실측·화면](week11/README.md) · [PDF 대조](week11/pdf-audit.md) |
| [week12](week12/) | 절차적 이펙트와 파티클(마법진·폭발·Profiler) | ✅ 완료 | [실측·화면](week12/README.md) · [PDF 대조](week12/pdf-audit.md) |
| [final-report](final-report/) | **기말보고서** — 7~12주차 변경점 · Web 빌드 3조건 × 2번 측정 · 분석 | ✅ 완료 | [보고서](final-report/README.md) · [측정 원문](final-report/measurements/) |

## 폴더 안내

```text
WEB2D_20201000_PROJECT/
├── week01/           수업 소개
├── week02/           프로젝트 준비·웹 빌드·PPU 결과
├── week03/           Batching·Sprite Atlas 결과
├── week04/           Tilemap 최적화 결과
├── week05/           카메라·UI·AI 에셋 결과
├── week06/           색 공간·팔레트·아트 가이드 결과
├── week07/           Normal Map·2D 입체감 결과
├── week08/           2D 라이트·그림자 결과
├── week10/           Shader Graph·피격 플래시 결과
├── week11/           Shader Graph 디졸브·소멸 연출 결과
├── week12/           절차적 마법진·파티클 폭발·Profiler 결과
├── final-report/     기말보고서 (Web 빌드 3조건 측정 · 분석)
├── Assets/           최신 누적 Unity 프로젝트
├── Packages/         Unity 패키지
├── ProjectSettings/  Unity 프로젝트 설정
└── docs/             전체 실습 요약
```

각 `weekXX` 폴더의 `README.md`에서 결과를 읽고 `screenshots/`에서 증거 화면을 확인할 수 있습니다. 2~5주차에는 **그 주차 완료 시점의 코드 링크**도 있습니다.

## 게임 실행

1. Unity Hub에서 **이 저장소의 루트 폴더**를 엽니다. Unity **6000.6.4f1**을 사용합니다.
2. `Assets/StarterProject/Scenes/SampleScene.unity`를 열고 **▶ Play**를 누릅니다.
3. WASD/방향키로 이동합니다. 최신 버전은 한글 레벨업·상점 UI와 팔레트 테마를 포함합니다. Tab으로 상점, T로 테마를 전환합니다.

주차 폴더는 실습 결과를 정리한 폴더이고, Unity 프로젝트는 하나를 누적해서 발전시킵니다.

[전체 주차 요약·제출 측정표와 이미지 보기](docs/course-summary.md)

<details>
<summary>5주차 제출 측정표와 생성·적용 이미지 펼치기</summary>

20201000 윤치혁 · 측정2026-10-20~21 · Game view1920×1080 · Chrome시크릿창1439×992

| 에디터 | DrawCalls | SetPass | Tris | FPS |
|---|---:|---:|---:|---:|
| 기존1회 | 10.73 | 16 | 8607.68 | 299.20 |
| 기존2회 | 10.82 | 16 | 8608.14 | 299.27 |
| AI1회 | 10.73 | 16 | 8607.64 | 233.52 |
| AI2회 | 10.45 | 16 | 8604.91 | 537.06 |

| 브라우저 | 기존 | AI |
|---|---:|---:|
| Network Load(s) | 0.191 | 0.249 |
| 전송량(MB) | 83.992324 | 84.012773 |
| FPS 중앙값 | 120.1 | 120.0 |
| p95(ms) | 9.3 | 9.2 |

Load는 HTML load 이벤트다. 에디터FPS 변동이 커 AI 성능 향상으로 해석하지 않는다. [조건·분석·한계](week05/README.md)를 함께 확인한다.

![제공 원본 및 직접 생성 로봇·드론](week05/screenshots/generated-sources.png)

![Unity 적용 화면](week05/screenshots/ai-applied.jpg)

</details>

## 6주차 제출 자료

Linear/Gamma 비교와 1·2·1 팔레트를 적용했습니다.  
버튼 5상태·갈무리11 한글 UI·배경/캐릭터 조명을 통일했습니다.  
틴트 비용과 게임 전후 2회를 측정하고 접근성·아트 가이드를 정리했습니다.

[측정 #1·#2·#3 원문 및 제출 기록표](week06/README.md) · [ArtGuide](Assets/CG2Week6/ArtGuide/ArtGuide.md)

![6주차 스와치](Assets/CG2Week6/ArtGuide/palette_swatch.png)

<details>
<summary>6주차 PDF 제출 기록표 펼치기</summary>

## PDF 제출 기록표

측정 일시: 2026-10-23 12:14~12:29 KST. 픽셀은 RGB 0~255 실제 출력 값이다. PDF 예시와 1 정도 차이 나는 값도 수정하지 않았다.

| 측정 #1 | Linear | Gamma |
|---|---|---|
| B 라이트 1개 중심 | 186, 186, 186 | 127, 127, 126 |
| B 라이트 2개 겹침 | 128, 128, 128 | 128, 128, 128 |
| D sRGB OFF | 241, 184, 120 | 224, 122, 48 |

| 측정 #2 SetPass | ON | OFF |
|---|---:|---:|
| SpriteRenderer.color | 15 | 15 |
| material.color | 15 | 115 |
| MaterialPropertyBlock | 115 | 20 |

| 측정 #3 상점 DC / SetPass | 5주차 | 색 + 영문 폰트 | 6주차 |
|---|---:|---:|---:|
| 1회 | 16 / 23 | 17 / 24 | 13 / 18 |
| 2회 | 17 / 23 | 18 / 24 | 14 / 18 |

| Player와 바닥 명도 대비 | 값 |
|---|---:|
| 5주차 | 3.12:1 |
| 전역 조명 하나 | 2.80:1 (기준 미달) |
| 조명 분리 | 3.57:1 (기준 통과) |


</details>

## 7주차 제출 자료

노멀 맵을 밝기·외곽·혼합으로 만들어 비교하고, 캐릭터는 혼합·타일은 밝기로 5장을 만들었습니다.  
Sprite Editor → Secondary Textures에 `_NormalMap`으로 연결하고(5/5), 테스트 조명의 Normal Maps를 Disabled → Accurate로 바꿨습니다.  
우리 게임 플레이어 입체감 점수 **0.0 → 19.7**, 비용은 DrawCalls +5 · SetPass +2 · +3.9 MB · 그림 메모리 +148.4 KB. 체크포인트 경고 0개.

[측정 #1·#2·#3 원문 및 제출 기록표](week07/README.md) · [PDF 대조](week07/pdf-audit.md)

![7주차 노멀 맵 끄기·켜기](Assets/CG2Week7/Captures/week7_normalmap_before_after.png)

<details>
<summary>7주차 PDF 제출 기록표 펼치기</summary>

학번 20201000 · 이름 윤치혁 · 측정 2026-11-27 16:29~16:41 KST · Game 뷰 1920×1080

| 측정 | 적을 값 | 결과 |
|---|---|---|
| #1 실험 씬 | 기사 A · B · C 점수 | 4.3 · 24.7 · 19.8 |
| #1 실험 씬 | 전체 평균 (빛 ← / →) | A 106 / 105 · B 96 / 99 · C 106 / 64 |
| #3-1 플레이어 | Disabled · Accurate | 0.0 → 19.7 |
| #3-2 비용 | ⓑ DrawCalls · SetPass · 메모리 | 14 · 18 · 181.2 MB |
| #3-2 비용 | ⓓ DrawCalls · SetPass · 메모리 | 19 · 20 · 185.1 MB |
| #3-2 비용 | 차이 (ⓓ − ⓑ) | +5 · +2 · +3.9 MB |

![조명 이동 GIF — 왼쪽 Accurate · 오른쪽 Disabled](week07/screenshots/week7_light_move.gif)

</details>

## 8주차 제출 자료

바닥 · 벽 그림을 밝게 다시 칠하고(반사율 2.8% → 48.1%) 환경광을 0.06으로 낮춰 횃불 · 가로등 · 랜턴으로 명암 폭 **8 → 128**을 만들었습니다.  
Tilemap_Wall에 Shadow Caster 2D를 붙이고 Casting Source를 CompositeCollider2D(도형 28개)로 고쳐 그늘 면적 **0.0% → 6.6%** · 깊이 58%.  
그림자 조명 하나 = DrawCalls +8 · SetPass +20 · +3.95 MB (일반 조명 +2 · +2 · 0). 체크포인트 경고 0개.

[측정 #1·#3·#4·#6 원문 및 제출 기록표](week08/README.md) · [PDF 대조](week08/pdf-audit.md)

![8주차 7주차 · 조명 · 그림자](Assets/CG2Week8/Captures/week8_before_after.png)

<details>
<summary>8주차 기둥 사이를 걷는 GIF 펼치기</summary>

![기둥 사이를 걷는 GIF](week08/screenshots/week8_walk_pillars.gif)

</details>

## 10주차 제출 자료

`SpriteRenderer.color` 흰색 플래시는 곱하는 색이라 화면을 **0.0%** 바꿨습니다. Sprite Lit Shader Graph `SG_HitFlash`(Lerp(그림, FlashColor, FlashAmount))로 바꾸자 같은 `OnHit()` 신호로 **100.0%**.  
Lerp 계산 차이 0.000 ~ 0.001(Linear), 조명 밖 흰색 플래시 96 → HDR Intensity 2로 255, 노멀 맵 입체감 20.6 유지.  
URP 권장대로 `.material` 복사본 + `OnDestroy`에서 `Destroy` — 적 20마리 복제 비용이 공유와 같다(34 · 22, 머티리얼 +20). 체크포인트 경고 0개.

[측정 #1·#3·#5·#6 원문 및 제출 기록표](week10/README.md) · [PDF 대조](week10/pdf-audit.md)

![10주차 맞기 전 · 맞은 직후](week10/screenshots/week10_hit_before_after.png)

<details>
<summary>10주차 Shader Graph 창 · 피격 플래시 GIF 펼치기</summary>

![SG_HitFlash](week10/screenshots/3-0-shader-graph-step3-final.jpg)

![피격 플래시 GIF](week10/screenshots/week10_hit_flash.gif)

</details>

## 11주차 제출 자료

지금 적은 죽은 다음 프레임(24 ms)에 **100% → 0%**로 꺼졌습니다. 10주차 그래프를 복제한 `SG_Dissolve`(Simple Noise · Remap · Step → Alpha, Alpha Clipping)에 빛나는 경계(Smoothstep · HDR 주황 Intensity 3)를 더하고,  
`EnemyAI.OnDeath`를 물리 끄기 → 0.8초 동안 `_DissolveAmount` 0 → 1 → 풀 반환으로 바꿨습니다. 적마다 `.material` 복사본이라 동시에 죽어도 섞이지 않고(공유 5/5 → 복사본 1/5),  
`Health.OnEnable` 초기화로 죽은 채 나오던 적 36마리 → 0마리. 체크포인트 경고 0개.

[측정 #1~#6 원문 및 제출 기록](week11/README.md) · [PDF 대조](week11/pdf-audit.md)

![11주차 소멸 전 · 중 · 후](week11/screenshots/week11_death_frames.png)

<details>
<summary>11주차 Shader Graph 창 · 스타일 비교 펼치기</summary>

![SG_Dissolve](week11/screenshots/3-0-shader-graph-step3-final.jpg)

![화염 · 마법 · 재](week11/screenshots/week11_styles.png)

</details>

## 12주차 제출 자료

텍스처 없이 Polar Coordinates · Sine · Time으로 마법진(`SG_MagicCircle`)을 그렸습니다 — 넓이 9.0% · 마디 8 · 텍스처 0장 · 45.0°/초 · 2.12초 맥동.  
Particle System 실험대로 동시 파티클 = Rate × Lifetime(20 · 40)을 확인하고, 섬광 · 파편 · 연기 세 층의 `FX_Explosion`을 만들었습니다(31 · 39 · 38 · 22 · 8 · 1개).  
총알 Trail Renderer의 긴 선 11발 → `Clear()`로 0발 · 꼬리 152 ms, 적은 타는 동안 불씨 최대 25 → 802 ms에 폭발. Profiler `CG2 Spawn FX` 폭발 10개 400 B · 1.83 ms, 흔한 실수 2640 B. 체크포인트 경고 0개. Web 빌드 브라우저 실행 확인.  
**과제(전투 이펙트 1종)**: 총알이 맞은 자리에서 날아온 쪽으로 튀는 피격 불꽃 `FX_HitSpark`(섬광 + 불똥 10개, 0.4초) — Profiler `CG2 Hit FX` 20초 명중 20번 · 1번 40 B · 0.394 ms · 남은 불꽃 0개.

[측정 #1~#6 원문 및 제출 기록](week12/README.md) · [과제 기록](week12/README.md#과제-기록--전투-이펙트-1종-피격-불꽃-fx_hitspark) · [PDF 대조](week12/pdf-audit.md)

![12주차 폭발 세 층](week12/screenshots/week12_explosion_layers.png)

![12주차 과제 — 피격 불꽃 FX_HitSpark 시간별](week12/assignment/screenshots/a-1-hitspark-time.png)

<details>
<summary>12주차 마법진 · Profiler 펼치기</summary>

![SG_MagicCircle](week12/screenshots/1-2-magic-circle-graph-final.jpg)

![Profiler CG2 Spawn FX](week12/screenshots/5-1-profiler-cg2-spawn-fx-hierarchy.jpg)

</details>
