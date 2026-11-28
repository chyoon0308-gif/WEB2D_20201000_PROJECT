# 컴퓨터그래픽스(2) — 주차별 실습

**20201000 윤치혁** · 2026학년도 2학기 · 담당교수 최도현
**10주차까지 완료 (9주차는 실습 없음) · 다음 실습: 11주차**
최종 정리: 2026-11-28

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
