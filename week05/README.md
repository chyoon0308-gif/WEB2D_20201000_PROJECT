[← 전체 주차 목차](../README.md)

# 5주차 — 카메라·UI 구성과 에셋

20201000 윤치혁 · 2026-10-20~21 KST · Unity 6000.6.4f1 / macOS M2 Pro / Metal.
기준: 제공 「5주차 카메라·UI 구성과 에셋(수정됨)」35쪽. 예시 수치를 복사하지 않고 실제 실행값을 기록했다.

## 실행

Unity Hub에서 `WEB2D_20201000_PROJECT`를 열고 `Assets/StarterProject/Scenes/SampleScene.unity`를 열어 Play한다. WASD/방향키 이동, Tab 또는 SHOP으로 상점. 최종 저장 상태는 로봇 Player·드론 Enemy, Follow/Confiner ON, Shake/Zoom OFF, Size 7, 80×80 맵, Overlay 3 Canvas, World/UI Atlas ON이다.

로컬 Web 실행은 프로젝트 폴더에서 `python3 -m http.server 5515 --bind 127.0.0.1 --directory Builds/week05`, 이후 `http://127.0.0.1:5515/ai/`. `Builds`는 Git 제외이므로 새로 내려받은 프로젝트는 Unity에서 Web Development 빌드를 먼저 만든다. `Week05/Build AI Web`은 **현재 씬**을 빌드한다. baseline 메뉴도 에셋을 자동 복원하지 않으므로 비교할 에셋 상태를 먼저 설정해야 한다.

## 카메라

기존 CameraFollow 두 컴포넌트와 4주차 카메라 경계를 꺼 Cinemachine과의 충돌을 해소했다. 80타일×0.5=40유닛, 경계 ±20. Size 7·16:9에서 카메라 x 범위 ±7.5556, y 범위 ±13이다. 실제 우상단 이동에서 Player=(18.545,18.545), Confiner ON 카메라=(7.5556,13), OFF=(18.545,18.545)를 확인했다. [로그](camera-verification.txt), [ON](screenshots/confiner-corner-on.jpg), [OFF](screenshots/confiner-corner-off.jpg).

Full HD·원점 고정·이동 없음. 화면 높이 H=1080, PPU=64일 때 화면 px/텍셀=H/(2×Size×PPU). 정확히 1이 되는 Size는 8.4375다. 더 넓은 시야는 청크 컬링 경계를 넘어 Tris를 늘린다.

| Size | DrawCalls | SetPass | Tris | px/텍셀 | 시야 W×H |
|---:|---:|---:|---:|---:|---:|
| 5 | 6 | 13 | 8570 | 1.688 | 17.8×10 |
| 7 | 6 | 13 | 8570 | 1.205 | 24.9×14 |
| 8.4375 | 6 | 13 | 8570 | 1.000 | 30×16.9 |
| 10 | 6 | 13 | 11130 | 0.844 | 35.6×20 |
| 12 | 6 | 13 | 11130 | 0.703 | 42.7×24 |

Size 12의 가로 시야는 40유닛 맵보다 넓어 Confiner로도 바깥을 모두 감출 수 없다. 최종은 7로 복구했다. 제공 CameraSizeProbe는 Editor 콜백에서 Screen 크기를 잘못 읽어 Camera.main.pixelWidth/pixelHeight로 교정했다. [실측 원문](size-measurements.txt).

## UI

기존 HUD를 1920×1080·1280×720·Free Aspect에서 확인한 후 Static(0), Dynamic(1), Popup(10) Canvas로 나눴다. Scale With Screen Size, 기준1920×1080, Match0.5, 모서리 앵커, 비클릭 Graphic Raycast OFF를 적용했다. UI Sorting Layer는 FX 뒤에 등록했다.

실제 전투로 레벨업→3카드→Power를 선택했다. 레벨업 중 Tab 상점 차단, 30Gold Potion 구매→0Gold, 잔액 부족 버튼 비활성, 닫은 뒤 timeScale=1을 확인했다. 별도 기능 테스트로 90XP를 주입해 두 레벨업 창을 차례로 선택하고 pause 해제를 확인했다. 이 XP 주입은 실제 전투 측정과 분리했다. [실행 로그](ui-verification.txt).

| 비교 | Frame Debugger UI 이벤트 | 전체 이벤트 | 위치 |
|---|---:|---:|---|
| 분리 Overlay | Draw Mesh 5 | 9 | 카메라 이후 UI |
| 합친 Overlay | Draw Mesh 3 | 7 | 카메라 이후 UI |
| Screen Space Camera | Canvas.RenderSubBatch 5 | 8 | Renderer2D/RenderLoop.Draw |
| World Space | Canvas.RenderSubBatch 5 | 8 | 월드 렌더 경로 |

Canvas를 합치면 GPU 호출은 줄지만, 자주 변하는 값이 정적 요소까지 같은 Canvas의 재구성 대상으로 만든다. 분리는 재구성 범위를 줄이는 선택이다. CPU 재구성 시간은 이번에 직접 계측하지 않았으므로 CPU 성능 향상량을 단정하지 않는다. [분리](screenshots/fd-split.jpg), [합침](screenshots/fd-merged.jpg), [Camera](screenshots/fd-camera.jpg), [World](screenshots/fd-world.jpg). 최종은 분리 Overlay다.

## 에셋과 에디터 측정

제공 AI 패키지의 정리된 원본 5장을 확인하고 11종을 가공했다. 패키지 원본은 이미 워터마크·플레이어 바닥띠가 제거된 버전이다. 직접 생성한 로봇/드론으로 Player/Enemy를 다시 교체했다. [생성 요구사항](asset-prompts.md), [가공 기록](custom-art-processing.txt), [가독성](readability.txt), [체크포인트](checkpoint.txt).

Player64², Enemy48², Projectile24², 아이콘32². PPU64, Point, 알파 정리, World/UI Atlas 재구성. 카드3개·상점4개의 숨은 기존 아이콘 참조도 교체했다. 생성 이미지에는 약한 음영이 남아 있어 완벽한 단색이라고 주장하지 않는다.

Game view1920×1080, Atlas ON, 전투0~11초, 0.5초 간격 각22표본. DrawCalls/SetPass/Tris/Verts는 표본 평균, FPS는 총 프레임/총시간이다.

| 실행 | DrawCalls | SetPass | Tris | Verts | FPS |
|---|---:|---:|---:|---:|---:|
| 기존1 | 10.73 | 16 | 8607.68 | 17207.14 | 299.20 |
| 기존2 | 10.82 | 16 | 8608.14 | 17207.77 | 299.27 |
| AI1 | 10.73 | 16 | 8607.64 | 17207.09 | 233.52 |
| AI2 | 10.45 | 16 | 8604.91 | 17203.82 | 537.06 |
| 기존 2회 평균 | 10.775 | 16 | 8607.91 | 17207.46 | 299.24 |
| AI 2회 평균 | 10.590 | 16 | 8606.28 | 17205.45 | 385.29 |

[원본 CSV](editor-samples.csv), [집계](editor-summary.json). AI1의 0초 전환 표본은 제외하되 CSV에 보존했다. 에디터 FPS는 반복 간 변동이 크고 백그라운드 작업·초기 임포트 등의 영향을 통제하지 못했다. **AI가 FPS를 개선했다는 근거로 쓰지 않는다.** 배칭/SetPass는 거의 같고 적·투사체 수와 Tight 메시가 작은 geometry 차이를 만든다.

PDF25~26쪽은 ‘참고만 하기’이므로 슬라이드의 PNG/GPU/빌드 용량 수치를 실측으로 옮기지 않았다. RGBA32 텍스처 비용은 가로×세로×4B, Atlas 비용은 패킹 크기와 포맷에 따른다. 원본 PNG의 압축 크기와 GPU 메모리는 다른 양이다.

## 브라우저 측정

Chrome 시크릿, 확장 프로그램 없는 측정 창, 확대100%, outer1439×992, inner1439×871, DPR2, 실제 canvas2560×1440(CSS1280×720). 개발용 무압축 Web 빌드·로컬 HTTP로 비교했다. 두 빌드 모두 성공·컴파일 오류0; [기존 빌드](build-baseline.txt), [AI 빌드](build-ai.txt).

브라우저 연결은 시크릿 창을 native UI로 선택하고 한 측정 동안 전면 유지하여 해결했다. 긴 콘솔 입력 누락을 피하려고 PDF29쪽과 같은 rAF 평균/p95/max 계산을 [browser-probe.js](browser-probe.js)에 미리 넣고 `w5()`로 실행했다. 초기3초 제외 후10초를 측정한다. 자동 반복도 같은 함수를 호출한다. 양쪽 동일 계측 오버레이를 사용했으며, 측정 중 hidden=false를 확인했다. 콘솔 직접 실행은 별도 증거이며 중앙값에 추가하지 않았다.

| 지표 | 기존 | AI |
|---|---:|---:|
| Network Load | 0.191s | 0.249s |
| 전송량 | 83.992324MB | 84.012773MB |
| FPS (3회 중앙값) | 120.1 | 120.0 |
| 평균 프레임 시간 | 8.33ms | 8.33ms |
| p95 | 9.3ms | 9.2ms |
| max (각 회 max의 중앙값) | 9.4ms | 10.3ms |
| >50ms 프레임 (각3회) | 0 / 0 / 0 | 0 / 0 / 0 |
| JS heap 중앙값 | 97.996MB | 98.219MB |
| 작업 관리자 시크릿 탭 메모리(별도 시점) | 633MB | 626MB |
| 작업 관리자 GPU 메모리(별도 시점) | — 표시 | 303MB |

**Load는 HTML load 이벤트이며 Unity 게임 준비 완료 시간이 아니다.** Finish는 Unity 네트워크 이벤트로 계속 바뀌므로 게임 로딩 시간으로 쓰지 않았다. Network Disable cache ON. 전송량은 무압축 개발 빌드여서 PDF의 Brotli 예시와 직접 비교할 수 없다. JS heap은 WebAssembly·GPU를 포함한 전체 메모리가 아니다. 작업 관리자 값은 동일 renderer의 뒤로/앞으로 캐시 페이지까지 포함하고 GPU 열은 일부 시점에 —로 표시되므로 에셋별 GPU 사용량 차이를 단정하지 않는다.

| 실행 | FPS | avg ms | p95 ms | max ms |
|---|---:|---:|---:|---:|
| 기존1 | 120.1 | 8.33 | 9.3 | 9.4 |
| 기존2 | 120.1 | 8.33 | 9.3 | 9.4 |
| 기존3 | 120.4 | 8.31 | 9.2 | 9.9 |
| AI1 | 120.0 | 8.33 | 9.2 | 10.5 |
| AI2 | 120.0 | 8.33 | 9.2 | 10.3 |
| AI3 | 120.0 | 8.34 | 9.2 | 9.9 |

[전체 값](browser-results.json), [중앙값](browser-summary.json), [기존 Network](browser-baseline-network.txt), [AI Network](browser-ai-network.txt).

Rendering의 Frame rendering stats를 켜 120fps 표시와 GPU 항목을 확인했다. Performance도 10초 대기 후 정지했다(도구 조작 지연 포함 실제 trace 기존11.24초·AI11.55초). Main/Bottom-up에서 framework.js Function call, requestAnimationFrame, Animation frame fired, Commit과 profiling overhead를 확인했다. 이 기록은 별도 실행 구간이므로 전투0~11초 rAF 6회 표와 섞지 않는다. 멈춤 원인으로 특정 게임 함수를 단정하지 않는다. Frames와 Main 캡처는 [AI 타임라인](screenshots/ai-frames.jpg), 원문은 performance-*.txt 및 baseline-bottomup.txt.

1280×720 Responsive와 iPhone SE375×667에서 HUD의 모서리 배치와 게임 표시를 확인했다. 세로 화면은 가로 시야가 좁고 UI가 작아진다. 장치 에뮬레이션이며 실제 휴대전화 성능 측정이나 터치 조작 구현을 의미하지 않는다. [가로](screenshots/responsive-1280.jpg), [세로](screenshots/responsive-mobile-clean.jpg). 데스크톱으로 복구했다.

브라우저 경고에는 사용자 클릭 전 AudioContext 자동재생 제한, 사용하지 않는 URP 후처리 셰이더 stripping, 파일 동기화 API deprecation이 있었다. 게임 실행·측정은 성공했으며 ‘경고 없음’으로 보고하지 않는다. Unity 체크포인트의 경고0은 해당 검사 항목 결과다.

## 해석

같은 Atlas·머티리얼·Sorting Layer 규격을 유지한 작은 스프라이트 교체는 DrawCalls/SetPass를 거의 바꾸지 않았다. 브라우저는 디스플레이 동기화 상한 근처인120fps로 전후 차이가 작다. 에디터 수백fps와 직접 비교할 수 없다. 다운로드 약20.4KB 증가는 전체 개발 빌드에서 작으며, 그림의 복잡도를 GPU 렌더 비용 증가로 곧바로 해석할 수 없다.

## 제출 이미지

생성 원본 5종과 직접 생성 로봇·드론 2종:

![생성 원본 검수](screenshots/generated-sources.png)

Unity 적용 결과:

![AI 적용](screenshots/ai-applied.jpg)

[PDF 항목 대조표](pdf-audit.md)

## 이 주차 완료 시점의 프로젝트

[주차 완료 코드 보기](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/tree/847a18b) · [변경 기록](https://github.com/chyoon0308-gif/WEB2D_20201000_PROJECT/commit/847a18b)

이 폴더에는 해당 주차의 실습 기록·측정값·스크린샷을 보관한다. 최신 누적 Unity 프로젝트는 저장소 루트에서 실행한다.
