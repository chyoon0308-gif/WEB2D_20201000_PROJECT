# 4주차 수정 PDF 대조표

기준: `4주차 Tilemap 렌더링 최적화(수정됨).pdf` 27쪽. 검증일 2026-10-20. 실습 실행 증거는 [README](README.md), [측정 원문](measurements.txt), [준비·게임 로그](verification.txt)에 연결했다.

| PDF 쪽 | 요구/내용 | 처리 및 근거 |
|---|---|---|
| 1 | 주제 | Tilemap 렌더링 최적화 기록 작성 |
| 2 | 목차 | 준비→측정→분석→게임→GitHub 순서 적용 |
| 3 | 3주차 연결 | SRP 상태 처리와 Atlas 텍스처 통합 차이 분석 |
| 4 | SpriteRenderer/Tilemap 종류 | #1/#2/#5 실제 비교, 사용 용도 정리 |
| 5 | Starter 재임포트·2패키지·PPU64 | Starter 이미 모두 존재 화면, 패키지2개 임포트, 120장 이미64 로그. 변경0이므로 백업JSON 미생성 |
| 6 | Sorting Layer 등록·이동 | Ground→Wall→Default→Entity→FX; 씬1개/프리팹2개 렌더러 이동 |
| 7 | Light2D 대상 갱신·진단 | 실제 게임의 전역 조명에 모든 레이어 포함. 실습 씬은 제공 생성기의 조명 없는 기준 구성 유지 |
| 8 | 타일 생성 | PNG4/스프라이트48/Tile32/RuleTile1/규칙16, Grid0.5 |
| 9 | Mesh Type 및 Import 옵션 | 실제 ground PNG Inspector의 Multiple/Full Rect/Clamp/Point/64/RGBA32 확인 |
| 10 | RuleTile 연결 확인·정리 | 66칸, 마스크16/16, 선택 해제 Scene 확인 후 제공 메뉴로 패턴 삭제 |
| 11 | 씬·FullHD·Stats·Play | TilemapLab 생성, FullHD/Stats ON 캡처, 매 조건 Stop→Play |
| 12 | 옵션·Seed·Overlay | 20260401, Overlay OFF. #5만 map50/SpriteRenderer ON |
| 13 | Chunk vs Individual | #1/#2 비교, 개별 정렬과 비용 설명 |
| 14 | 컬링 vs 배칭 | Tris와 DrawCalls를 분리해서 분석 |
| 15 | #1 | 80/Chunk/Single/Auto 실측 2/5/8193 |
| 16 | Tris 역산 | 출력1 제외 8192tris=4096타일, 청크4개분. Frame Debugger 정점/인덱스 확인 |
| 17 | #2 | 80/Individual/Single/Auto 실측1401/10/2801 |
| 18 | 삼각형 감소와 성능 | #2의 geometry 감소와 draw증가/FPS감소 해석 |
| 19 | #3 | 80/Chunk/Mixed/Auto, 텍스처4종, 실측5/5/8193 |
| 20 | #4 | Single/Manual(4,4,4), 실측2/5/10241, 타일geometry25%증가 |
| 21 | #5 | map50/SpriteRenderer ON 실행1451/7/2901. 이후 OFF·map80 복원 |
| 22 | 기본5조건 표 | 실제 Console 수치로 표 작성 |
| 23 | 종합 분석 | 바닥·벽Chunk/정렬 필요시Individual/Auto유지, SRP·Atlas·Chunk 구분 |
| 24 | 게임60×60·충돌·카메라 | 기존 StarterProject 씬에3600바닥/549벽/Composite10경로. 누락된 경계 별도 보완 후 WASD실행으로 검증 |
| 25 | GitHub README·분석·캡처3장 | 루트 및 주차 README에 표·분석·#1/#2/#6 Stats 이미지 첨부 |
| 26 | 학번·이름·일시·6조건·Atlas | 20201000 윤치혁/2026-10-20, 추가#6 실측2/5/8193/1189.3, Mixed와 비교. '2장' 표기와 무관하게 명시된3조건 첨부 |
| 27 | 핵심 정리 | Draw/SetPass 병목, Chunk와 정렬 용도에 대한 분석 작성 |

## 자료와 환경의 차이 처리

- PDF의 게임 씬 예시 경로 대신 이미 사용 중인 `Assets/StarterProject/Scenes/SampleScene.unity`에 적용했다.
- 제공 파일의 Cinemachine 리그가 없어서 맵 생성기가 경계를 건너뛰었다. `Week04CameraBounds.cs`가 기존 CameraFollow 실행 후 Ground 경계를 기준으로 카메라를 제한한다. 제공 파일9개 자체는 수정하지 않았다.
- PDF의 Tris8192는 타일 geometry이고 이번 Stats8193은 최종 출력1개를 포함한다. 예시 숫자에 억지로 맞추지 않았다.
- PDF21쪽 대조군 괄호의 “#6”은 최종26쪽 표에서 #5이며, 최종 #6은 Atlas이다. 최종 표의 번호를 따랐다.
- 측정표 FPS는 Console 원문 값이고 이미지의 순간 FPS와 같을 필요가 없다. 장시간 통계나 Web 빌드 성능으로 확대 해석하지 않았다.
