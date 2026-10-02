# 컴퓨터그래픽스(2) — 웹 2D 게임 실습

> 2026학년도 2학기 · 담당교수 최도현  
> 최종 수정일: 2026-10-02

Unity Universal 2D 프로젝트 하나를 발전시키며 1~15주차 기록을 누적하는 수업 저장소입니다.
수업에서 제공한 Starter Project v8을 기준으로 실습합니다.

## 프로젝트 개요

| 항목 | 내용 |
|---|---|
| Unity 프로젝트 이름 | `WEB2D_학번_PROJECT` — 학번 확인 후 확정 |
| 개인 게임 주제 / 아트 | 선정 대기 |
| 기본 장르 | 2D 탑뷰 자동 전투 생존 게임 |
| 목표 플랫폼 | Web (WebGL 2) |
| 조작 | WASD / 방향키 이동, 가까운 적 자동 공격 |

## 개발 환경

| 항목 | 내용 |
|---|---|
| Unity | 6000.6.4f1 Apple Silicon 설치 진행 중 |
| 템플릿 | Universal 2D — 에디터 설치 후 생성 예정 |
| 렌더링 | Universal RP / 2D Renderer |
| 입력 | New Input System |
| UI | TextMesh Pro |
| 편집기 | Visual Studio Code |

PDF는 6000.6.x, 제공 README 예시는 6000.5.1f1을 안내합니다. 수정된 PDF에 맞춰 6000.6.4f1을 사용하며 실제 프로젝트 생성 후 버전을 확정합니다.

## 주차별 실습 기록

| 주차 | 내용 | 상태 |
|---|---|---|
| [1주차](docs/week01/README.md) | 수업 소개 및 진행 방식 | 자료 확인 |
| [2주차](docs/week02/README.md) | 프로젝트 준비, Starter 연동, 웹 빌드, PPU 비교 | 준비 중 |
| 3주차 | 렌더링과 최적화 | 예정 |
| 4주차 | Tile 렌더링 | 예정 |
| 5주차 | Sprite 적용 | 예정 |
| 6~7주차 | 2D 빛과 그림자 | 예정 |
| 8주차 | 자료 확인 후 기록 | 예정 |
| 9~10주차 | Shader 효과 | 예정 |
| 11~12주차 | 다수 오브젝트와 효과 | 예정 |
| 13~14주차 | 통합 및 최적화 | 예정 |
| 15주차 | Web 2D 게임 검증 | 예정 |

## 저장소 구성

- `Assets/StarterProject/`: 제공 패키지에서 원본 코드와 `.meta`를 복원한 상태
- `Packages/`, `ProjectSettings/`: Universal 2D 프로젝트 생성 후 추가 예정
- `docs/weekXX/`: 주차별 README와 실제 실습 캡처
- `.gitignore`: 수업 제공 파일 적용. 자동 생성 폴더 및 빌드 출력 제외
- `LocalMaterials/`, `Backups/`: 로컬 전용, Git 추적 제외

현재는 에디터 설치 전 준비 상태입니다. 아직 실행 가능한 Unity 프로젝트나 Web 빌드가 완성된 것은 아닙니다.

## 실행 방법

프로젝트 생성 후 다음 순서로 실행합니다.

1. 지정된 Unity 버전으로 프로젝트 루트를 엽니다.
2. `Assets/StarterProject/Scenes/SampleScene.unity`를 엽니다. 최초에는 [2주차 준비 절차](docs/week02/README.md)를 먼저 수행합니다.
3. Play로 이동, 자동 공격, 적 스폰, HUD, 게임 오버 및 재시작을 확인합니다.
4. 웹 테스트는 `File → Build Profiles → Web → Build And Run`을 사용합니다.

## 기록 원칙

체크리스트는 실제 완료·확인한 항목만 체크합니다. 빌드 시간, 실행 화면, 측정 결과는 실행 후 기록합니다. 주차별 완료 시점은 Git 커밋과 태그로 보존합니다.

## 참고 자료

- 1주차 그래픽스(2) 수업 소개(수정됨).pdf
- 2주차 웹게임(2D) - 프로젝트 준비(수정됨).pdf
- 2주차 실습 파일 (1).zip: `.gitignore`, README 양식, Starter Project v8
