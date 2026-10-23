# 컴퓨터그래픽스(2) — 주차별 실습

**20201000 윤치혁** · 2026학년도 2학기 · 담당교수 최도현
**5주차까지 완료 · 다음 실습: 6주차**
최종 정리: 2026-10-23

주차 폴더를 클릭하면 실습 내용, 측정표, 스크린샷, PDF 대조표를 볼 수 있습니다.

| 폴더 | 수업 내용 | 진행 상태 | 결과 |
|---|---|---|---|
| [week01](week01/) | 수업 소개·진행 방식 | 자료 확인 | [소개](week01/README.md) |
| [week02](week02/) | 2D 프로젝트 준비·웹 빌드·PPU | ✅ 완료 | [실습 기록](week02/README.md) · [PDF 대조](week02/pdf-audit.md) |
| [week03](week03/) | Batching·Sprite Atlas | ✅ 완료 | [실측·분석](week03/README.md) · [PDF 대조](week03/pdf-audit.md) |
| [week04](week04/) | Tilemap 렌더링 최적화 | ✅ 완료 | [6조건 측정](week04/README.md) · [PDF 대조](week04/pdf-audit.md) |
| [week05](week05/) | 카메라·UI·AI 에셋·브라우저 성능 | ✅ 완료 | [실측·분석](week05/README.md) · [PDF 대조](week05/pdf-audit.md) |
| 6주차 | 자료 수령 후 진행 | 미진행 | — |

## 폴더 안내

```text
WEB2D_20201000_PROJECT/
├── week01/           수업 소개
├── week02/           프로젝트 준비·웹 빌드·PPU 결과
├── week03/           Batching·Sprite Atlas 결과
├── week04/           Tilemap 최적화 결과
├── week05/           카메라·UI·AI 에셋 결과
├── Assets/           최신 누적 Unity 프로젝트
├── Packages/         Unity 패키지
├── ProjectSettings/  Unity 프로젝트 설정
└── docs/             전체 실습 요약
```

각 `weekXX` 폴더의 `README.md`에서 결과를 읽고 `screenshots/`에서 증거 화면을 확인할 수 있습니다. 2~5주차에는 **그 주차 완료 시점의 코드 링크**도 있습니다.

## 게임 실행

1. Unity Hub에서 **이 저장소의 루트 폴더**를 엽니다. Unity **6000.6.4f1**을 사용합니다.
2. `Assets/StarterProject/Scenes/SampleScene.unity`를 열고 **▶ Play**를 누릅니다.
3. WASD/방향키로 이동합니다. 5주차 최종 버전은 로봇·드론, 레벨업 카드와 상점 UI를 포함합니다.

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
