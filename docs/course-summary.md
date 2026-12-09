[← 주차별 목차](../README.md)

# 컴퓨터그래픽스(2) — 웹 2D 게임 실습

> 2026학년도 2학기 · 담당교수 최도현
> 최종 수정일: 2026-12-09  
> 진행 상태: **12주차까지 완료 (9주차 실습 없음) · 다음 실습 13주차**

Unity Universal 2D 프로젝트 하나를 발전시키며 1~15주차 기록을 누적하는 수업 저장소입니다.
수업에서 제공한 Starter Project v8을 기준으로 실습합니다.

## 프로젝트 개요

| 항목 | 내용 |
|---|---|
| Unity 프로젝트 이름 | `WEB2D_20201000_PROJECT` |
| 개인 게임 주제 / 아트 | 네온 아레나 (개인 기획명; 2주차 구현은 제공 샘플 그대로) |
| 기본 장르 | 2D 탑뷰 자동 전투 생존 게임 |
| 목표 플랫폼 | Web (WebGL 2) |
| 조작 | WASD / 방향키 이동, 가까운 적 자동 공격 |

## 개발 환경

| 항목 | 내용 |
|---|---|
| Unity | 6000.6.4f1 Apple Silicon + Web Build Support |
| 템플릿 | Universal 2D |
| 렌더링 | Universal RP / 2D Renderer |
| 입력 | New Input System |
| UI | TextMesh Pro |
| 편집기 | Visual Studio Code |

PDF는 6000.6.x, 제공 README 예시는 6000.5.1f1을 안내합니다. 수정된 PDF에 맞춰 6000.6.4f1을 사용합니다.

## 주차별 실습 기록

| 주차 | 내용 | 상태 |
|---|---|---|
| [1주차](../week01/README.md) | 수업 소개 및 진행 방식 | 자료 확인 |
| [2주차](../week02/README.md) | 프로젝트 준비, Starter 연동, 웹 빌드, PPU 비교 | 완료 · Inspector/실제 Play 비교 확인 |
| [3주차](../week03/README.md) | Batching·Sprite Atlas·5000개 성능 비교 | 완료 · 실측표/Frame Debugger/Atlas 분석 |
| [4주차](../week04/README.md) | Tilemap·컬링·Atlas·게임 맵 적용 | 완료 · 6조건 실측/충돌·카메라 경계 확인 |
| [5주차](../week05/README.md) | 카메라·UI·AI 에셋·Web 측정 | 완료 |
| [6주차](../week06/README.md) | 색 공간·팔레트·한글 UI·아트 가이드 | 완료 · Linear/Gamma 실측/팔레트·접근성 검증 |
| [7주차](../week07/README.md) | Normal Map·2D 입체감 | 완료 · 측정 #1·#2·#3/Sprite Editor 연결/체크포인트 경고 0 |
| [8주차](../week08/README.md) | 2D 라이트와 그림자 | 완료 · 측정 #1~#6/Shadow Caster 2D/체크포인트 경고 0 |
| 9주차 | — | 실습 없음 |
| [10주차](../week10/README.md) | Shader Graph 기초·피격 효과 | 완료 · 측정 #1~#6/SG_HitFlash · M_HitFlash · HitReceiver/체크포인트 경고 0 |
| [11주차](../week11/README.md) | Shader Graph 응용·소멸 연출 | 완료 · 측정 #1~#6/SG_Dissolve · M_Dissolve · EnemyAI · Health/체크포인트 경고 0 |
| [12주차](../week12/README.md) | 절차적 이펙트와 파티클 | 완료 · 측정 #1~#6/SG_MagicCircle · FX_Explosion · Trail · EnemyAI/체크포인트 경고 0 · 과제 피격 불꽃 FX_HitSpark |
| 13~14주차 | 통합 및 최적화 | 예정 |
| 15주차 | Web 2D 게임 검증 | 예정 |

## 저장소 구성

- `Assets/StarterProject/`: 제공 v8 원본 코드와 `.meta`, 생성된 아트·프리팹·씬
- `Packages/`, `ProjectSettings/`: Universal 2D 프로젝트 설정
- `weekXX/`: 주차별 README, PDF 대조표(`pdf-audit.md`), 측정 원문, 실제 실습 캡처
- `docs/course-summary.md`: 전체 주차 요약 (이 문서)
- `.gitignore`: 수업 제공 파일 적용. 자동 생성 폴더 및 빌드 출력 제외
- `LocalMaterials/`, `Backups/`: 로컬 전용, Git 추적 제외

2주차 실습 결과, 비교 캡처 및 검증 기록은 [2주차 README](../week02/README.md)에 있습니다. 수업 원본 게임 스크립트를 수정하지 않았습니다.

## 실행 방법

다음 순서로 실행합니다.

1. 지정된 Unity 버전으로 프로젝트 루트를 엽니다.
2. `Assets/StarterProject/Scenes/SampleScene.unity`를 엽니다. 최초에는 [2주차 준비 절차](../week02/README.md)를 먼저 수행합니다.
3. Play로 이동, 자동 공격, 적 스폰, HUD, 게임 오버 및 재시작을 확인합니다.
4. 웹 테스트는 `File → Build Profiles → Web → Build And Run`을 사용합니다.

## 기록 원칙

체크리스트는 실제 완료·확인한 항목만 체크합니다. 빌드 시간, 실행 화면, 측정 결과는 실행 후 기록합니다. 주차별 완료 시점은 Git 커밋과 태그로 보존합니다.

## 참고 자료

- 1주차 그래픽스(2) 수업 소개(수정됨).pdf
- 2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf
- 2주차 실습 파일 (1).zip: `.gitignore`, README 양식, Starter Project v8
- 3주차 Batching과 Sprite Atlas(수정됨).pdf 및 실습 ZIP
- 4주차 Tilemap 렌더링 최적화(수정됨).pdf
- 5주차 수업 PDF 및 제공 AI 에셋
- 6주차 색공간과아트가이드(수정됨).pdf
- 7주차 Normal Map과 2D 입체감(수정됨).pdf 및 7주차_CG2Week7.unitypackage
- 8주차 2D 라이트와 그림자(수정됨).pdf 및 8주차_CG2Week8.unitypackage
- 10주차 Shader Graph 기초 - 피격 효과(수정됨).pdf 및 10주차_CG2Week10.unitypackage · 10주차_shader_graph.html · 10주차_HitReceiver.cs
- 11주차 Shader Graph 응용 - 소멸 연출(수정됨).pdf 및 11주차_CG2Week11.unitypackage · 11주차_dissolve.html
- 12주차 절차적 이펙트와 파티클(수정됨).pdf 및 12주차_CG2Week12.unitypackage · 12주차_fx.html

## 2주차 제출본

- [실습 기록과 캡처](../week02/README.md)
- [2주차 태그 및 백업 ZIP](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/releases/tag/week02)

## 2주차 추가 검증 (2026-10-20)

- Unity 에디터 Play: 이동·전투·레벨 상승·게임 오버 확인 (Score 30, Lv.2, 19.3초).
- Web - Desktop - Development 프로필 생성 후 Build And Run 성공 (129.741초).
- Chrome에서 게임 오버와 Restart 확인 (Score 20, 14.7초 → Score 0, HP 복원).
- [캡처와 세부 기록](../week02/README.md). [PDF 35쪽 전체 대조](../week02/pdf-audit.md)와 Live Server 실행을 추가했다. Inspector 직접 확인과 PPU/Scale 실제 Play 비교 캡처도 완료했으며 기본값으로 복원했다.

프로젝트는 바탕화면 `WEB2D_20201000_PROJECT`를 Unity Hub의 Add project from disk로 추가하여 연다.

## 3주차 제출본

- [성능 측정표·Frame Debugger·실습 기록](../week03/README.md)
- [PDF 33쪽 대조표](../week03/pdf-audit.md) · [실측 CSV](../week03/measurements.csv)
- Unity에서 `CG2 Lab → 드로우콜 실습 씬 열기` 후 Play. 최종 저장 조건은 Random 5000 / Material Variants ON / SRP ON / Atlas ON.


## 4주차 제출본

학번 **20201000** · 이름 **윤치혁** · 측정 **2026-10-20**. Full HD 1920×1080, Orthographic Size 7, Seed 20260401, Overlay OFF. Unity 6000.6.4f1 / Metal Editor Play에서 측정했다.

| # | 맵 | 렌더 모드 | 텍스처 | 청크컬링 | DrawCalls | SetPass | Tris | FPS |
|---|---|---|---|---|---:|---:|---:|---:|
| 1 | 80×80 | Chunk | Single | Auto | 2 | 5 | 8,193 | 939.9 |
| 2 | 80×80 | Individual | Single | Auto | 1,401 | 10 | 2,801 | 476.1 |
| 3 | 80×80 | Chunk | Mixed | Auto | 5 | 5 | 8,193 | 1,091.3 |
| 4 | 80×80 | Chunk | Single | Manual (4,4,4) | 2 | 5 | 10,241 | 841.2 |
| 5 | 50×50 | SpriteRenderer | Single | — | 1,451 | 7 | 2,901 | 386.1 |
| 6 | 80×80 | Chunk | Mixed+Atlas | Auto | 2 | 5 | 8,193 | 1,189.3 |

FPS는 제공 코드의 Console 평활값이며 장시간 평균은 아니다. 캡처 시점의 Stats FPS와 다를 수 있다. Mixed의 텍스처 4종을 Atlas 1종으로 묶자 DrawCalls가 **5→2**, Tris와 SetPass는 동일했다. Individual은 삼각형이 적어도 DrawCalls가 크게 늘었다. Manual 컬링은 Auto보다 타일 geometry를 25% 더 처리했다. 최종 출력용 삼각형 1개는 Frame Debugger로 분리 확인했다.

- [준비·6조건·추가 분석·게임 적용 전체 기록](../week04/README.md)
- [PDF 27쪽 대조표](../week04/pdf-audit.md) · [실측 원문](../week04/measurements.txt)
- 60×60 게임 맵에서 실제 키 입력으로 벽 충돌 및 카메라 가로 ±2.5556/세로 ±8 제한을 확인했다. 제공 패키지에 빠진 카메라 경계는 별도 컴포넌트로 보완했고 수업 C# 원본 9개는 유지했다.
- 게임은 **Week04 → Open game scene**, 실습은 **CG2 Lab → 4주차 준비 → 5. 타일맵 실습 씬 열기**에서 연다.

<details>
<summary>PDF 제출용 Stats 캡처 3장 (#1, #2, #6)</summary>

### #1 Chunk Single

![4주차 조건 1](../week04/screenshots/case-01.jpg)

### #2 Individual Single

![4주차 조건 2](../week04/screenshots/case-02.jpg)

### #6 Chunk Mixed+Atlas

![4주차 조건 6](../week04/screenshots/case-06.jpg)

</details>

## 5주차 — 카메라·UI 구성과 에셋

학번 **20201000** · **윤치혁** · 측정2026-10-20~21. Cinemachine Follow/Confiner, 80×80 게임 맵, Size 5단계, 3 Canvas HUD·레벨업·상점, Canvas/Render Mode 비교, 제공 AI 에셋11종과 직접 생성한 로봇·드론 적용, Sprite Atlas 재구성, Web 실행을 진행했다.

Game view **1920×1080** · Atlas ON · 전투0~11초, 각22표본. 아래 DrawCalls/SetPass/Tris는 구간 평균이다.

| 에디터 | DrawCalls | SetPass | Tris | FPS |
|---|---:|---:|---:|---:|
| 기존 에셋1회 | 10.73 | 16 | 8607.68 | 299.20 |
| 기존 에셋2회 | 10.82 | 16 | 8608.14 | 299.27 |
| AI 에셋1회 | 10.73 | 16 | 8607.64 | 233.52 |
| AI 에셋2회 | 10.45 | 16 | 8604.91 | 537.06 |

Chrome 시크릿 창 **1439×992**, 확대100%, DPR2, canvas2560×1440. 개발용 무압축 빌드. rAF는 초기3초 제외 후10초씩3회 측정한 중앙값이다.

| 브라우저 | 기존 | AI |
|---|---:|---:|
| Network Load(s) | 0.191 | 0.249 |
| 전송량(MB) | 83.992324 | 84.012773 |
| FPS | 120.1 | 120.0 |
| p95(ms) | 9.3 | 9.2 |

Load는 HTML load 이벤트로 Unity 준비 완료 시간과 다르다. 에디터 FPS는 반복 간 변동이 커 AI 적용에 따른 향상으로 해석하지 않는다. 브라우저 FPS는 동기화 상한 근처이며 전후 차이는 작다. Canvas 분리→합침은 UI Draw Mesh5→3으로 줄지만 CPU 재구성 범위와의 선택이다. 크기·PPU·Atlas 규격을 유지하면 그림 교체에 따른 배칭 비용 변화가 작다.

- [5주차 전체 결과·분석·실행 방법](../week05/README.md)
- [PDF35쪽 대조표](../week05/pdf-audit.md) · [에디터 원본](../week05/editor-samples.csv) · [브라우저6회 원본](../week05/browser-results.json)
- [수정한 생성 요구사항](../week05/asset-prompts.md) · [체크포인트](../week05/checkpoint.txt)
- Unity에서 `Assets/StarterProject/Scenes/SampleScene.unity`를 열어 Play하면 최종5주차 게임을 볼 수 있다.

### 생성 이미지 — 제공5종 및 직접 생성 로봇·드론

![5주차 생성 원본](../week05/screenshots/generated-sources.png)

### Unity 적용 결과

![5주차 AI 에셋 적용](../week05/screenshots/ai-applied.jpg)


## 6주차 — 색 공간과 아트 가이드 (2026-10-23)

[6주차 전체 실습·측정표·캡처](../week06/README.md) · [PDF 대조](../week06/pdf-audit.md) · [아트 가이드](../Assets/CG2Week6/ArtGuide/ArtGuide.md)

Linear/Gamma 실측, 1·2·1 팔레트, 버튼 5상태와 한글 UI, 조명 분리, 배칭 비용, 게임 전후 2회 및 접근성 검증을 기록했다. 최종 체크포인트 경고 0개.

## 7주차 — Normal Map과 2D 입체감 (2026-11-27)

[7주차 전체 실습·측정표·캡처](../week07/README.md) · [PDF 대조](../week07/pdf-audit.md)

실험 씬 입체감 점수 기사 A 4.3 → B 24.7(sRGB ON 기사 C는 빛 → 평균 106 → 64). 캐릭터는 혼합·타일은 밝기로 노멀 맵 5장을 만들고 Sprite Editor에서 `_NormalMap`으로 5/5 연결했다. 새 Spot Light 2D의 Normal Maps 기본값 Disabled를 Accurate · Distance 1로 바꿔 우리 게임 플레이어 점수 0.0 → 19.7, 비용 DrawCalls +5 · SetPass +2 · +3.9 MB · 그림 메모리 +148.4 KB. 체크포인트 경고 0개.

## 8주차 — 2D 라이트와 그림자 (2026-11-28)

[8주차 전체 실습·측정표·캡처](../week08/README.md) · [PDF 대조](../week08/pdf-audit.md)

7주차 화면 명암 폭 8(바닥 반사율 2.8%) → 그림 다시 칠하기(48.1%) · 환경광 0.06 · 횃불 · 가로등 · 랜턴으로 128. Shadow Caster 2D의 Casting Source를 TilemapCollider2D(도형 0개)에서 CompositeCollider2D(28개)로 고쳐 그늘 면적 0.0% → 6.6% · 깊이 58%, 그림자 방향은 빛의 반대 178~180°. 그림자 조명 하나 DrawCalls +8 · SetPass +20 · +3.95 MB. 체크포인트 경고 0개.

## 10주차 — Shader Graph 기초 · 피격 효과 (2026-11-28)

[10주차 전체 실습·측정표·캡처](../week10/README.md) · [PDF 대조](../week10/pdf-audit.md)

기존 color 플래시는 바뀐 픽셀 0.0%(곱하는 색). Sprite Lit Shader Graph SG_HitFlash — Blackboard MainTex · FlashColor(HDR) · FlashAmount(Slider 0~1) · NormalMap, Lerp → Base Color · A → Alpha · Normal 맵 → Normal (Tangent Space). 측정 #2 Lerp 차이 0.000~0.001(Linear), #3 조명 밖 96 → Intensity 2로 255, #4 DrawCalls · 입체감 20.6 그대로. HitReceiver를 `.material` 복사본 + unscaledDeltaTime + OnDestroy Destroy로 고쳐 #5 0.0% → 100.0% · 게임 정지 중 약 125 ms에 복귀, #6 복제(ⓔ) = 공유(ⓑ) 34 · 22 · 머티리얼 +20. 체크포인트 경고 0개.

## 11주차 — Shader Graph 응용 · 소멸 연출 (2026-11-30)

[11주차 전체 실습·측정표·캡처](../week11/README.md) · [PDF 대조](../week11/pdf-audit.md)

기존 적은 죽은 다음 프레임(24 ms)에 100% → 0%(SetActive). SG_HitFlash를 복제한 SG_Dissolve — Alpha Clipping ✓, UV → Simple Noise(NoiseScale 40) · DissolveAmount → Remap (0, 1)→(0.10, 0.70) → Step → × 그림 Alpha → Alpha, 경계는 Subtract → Smoothstep(0, EdgeWidth 0.08) → One Minus → Lerp(10주차 색, EdgeColor HDR 주황) → Base Color. 1-2 진행도 0.5에서 디졸브만 남은 픽셀 원래 색 100.0%(Clipping 차이 0픽셀), #2 0.5 → 42% → Remap 후 71%(이 PC에서 1.0에 4% 남음 — PDF 값 유지), #3 빛나던 픽셀 0.6에서 100.0% 지워짐 · 조명 밖 71 → Intensity 3에서 177. EnemyAI를 물리 끄기 → 0.8초 코루틴 → pool.Return으로, Health에 OnEnable 초기화 — #4 807 ms에 풀로, #5 진행도 0.76/0.37/0.00/0.37 · 공유 5/5 → 복사본 1/5, #6 죽은 채 나온 적 36 → 0 · 66마리 처치에 오브젝트 25개. 체크포인트 경고 0개.

## 12주차 — 절차적 이펙트와 파티클 (2026-12-09)

[12주차 전체 실습·측정표·캡처](../week12/README.md) · [PDF 대조](../week12/pdf-audit.md)

Sprite Unlit 그래프 SG_MagicCircle — Rotate(Time × Speed) → Polar Coordinates → 링(|R − 0.8| → Smoothstep → One Minus) × 마디(G × 6.28 → Sine → Step Edge 0) × 맥동(Sine → Remap 0.4 ~ 1) → Alpha. 1-2 넓이 9.0% · 마디 8 · 텍스처 0장, #1 45.0°/초 · 2.12초. #2 Rate × Lifetime 20 · 40 · Max 1000에서 막힘(PDF와 같음). FX_Explosion 섬광 · 파편 · 연기 — #3 섬광 0.1초 · 파편 0.5초에 2.8유닛 · 연기 1초에 가장 넓다. Projectile Trail(0.12 → 0 · 0.15초) — #4 긴 선 11발 · 5.22 → Init Clear · Retire emitting false로 0발 · 152 ms. EnemyAI 불씨 · deathFx — #5 불씨 최대 25 · 802 ms 폭발 · 최대 39. #6 Profiler CG2 Spawn FX Ⓐ 400 B · 1.83 ms, Ⓑ 2640 B(두 번 같음). 체크포인트 경고 0개. Web 빌드 브라우저 실행 확인.

과제(전투 이펙트 1종): FX_Explosion을 Duplicate한 피격 불꽃 FX_HitSpark — 섬광(0.08초 · 0.7) + 불똥(Burst 10 · 0.15 ~ 0.3초 · Arc 120°)을 Projectile.cs가 명중할 때 날아온 쪽으로 Instantiate. Profiler CG2 Hit FX 20초 명중 20번 · 1번 40 B · 0.394 ms · 0.40초 뒤 남은 불꽃 0개.
