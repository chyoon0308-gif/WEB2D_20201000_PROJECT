# 7주차 PDF 대조표

[실습 결과](README.md) · 기준: 「7주차 Normal Map과 2D 입체감(수정됨).pdf」 36쪽

| PDF 쪽 | 요구/학습 항목 | 수행 · 증거 |
|---|---|---|
| 1–3 | 목표 · 목차 · 오늘의 질문 4개 | README 「오늘의 질문에 답하기」에 실측으로 답함 |
| 4 | 6주차 완료 상태 Ctrl+S → Custom Package 임포트 → 메뉴 16+3 확인 · Missing signature → Import | `File → Save` 후 `Assets → Import Asset Package...`(Unity 6.6 메뉴명) · [확인 창](screenshots/0-import-missing-signature.jpg) · 메뉴 19개 확인 · 컴파일 오류 0 |
| 5–6 | N·L · 노멀 맵 색 = 방향 (128,128,255) | 1-3 결과로 확인 |
| 7 | 1-1 실험 씬 · Test Light를 씬 뷰에서 W로 좌우로 끌기 | [실험 씬](screenshots/1-1-lab-scene.jpg) · [←](screenshots/1-1-light-left.jpg) · [→](screenshots/1-1-light-right.jpg) |
| 8 | 1-2 스프라이트 해부 (셰이더 동일 · `_NormalMap` 하나 차이) | [stage1-console.txt](measurements/stage1-console.txt) |
| 9 | 1-3 공 다섯 지점 색 → 방향 | 8/246/173 값 PDF와 동일 · stage1-console.txt |
| 10–11 | 1-4 측정 #1 (Play 중) · 기사 C sRGB 해석 | 공 74.0 · A 4.3 · B 24.7 · C 19.8 · C 빛 → 평균 106 → 64 · [measure1-lab.txt](measurements/measure1-lab.txt) · Captures/measure1_lab_left_right.png |
| 12–13 | 노멀 맵 만드는 원리 · 밝기/외곽/혼합 | README 측정 #2 해석 |
| 14–15 | 2-1 측정 #2 · 비교 그림 | [measure2-methods.txt](measurements/measure2-methods.txt) · Captures/method_*.png 3장 |
| 16 | 2-2 스튜디오 직접 만들기 · 세기 12 · 디테일 1로 올려 % 변화 · 미리보기 빛 방향 · 저장 | 권장 23% / 세기 12 → 66% / 디테일 1 → 75% / 빛 0° · `player_robot_n.png` 저장 · 스튜디오 화면 5장 |
| 17 | 2-3 나머지 일괄 (투사체 경사 6px · 바닥 세기 2) | [stage2-3-batch.txt](measurements/stage2-3-batch.txt) |
| 18 | 연결 규칙 5가지 | 3-1/3-2 검사 ✓ · [노멀 맵 임포트 설정](screenshots/2-3-normalmap-import-settings.jpg) |
| 19 | (직접) Sprite Editor → Secondary Textures → + → Name ▼ `_NormalMap` → 끌어 넣기 → Apply | 단계별 화면 6장 (3-0-*.jpg) · `player_robot.png.meta`에 `_NormalMap` 기록 |
| 20 | 3-1 검사 · 3-2 전체 연결 5/5 (이번에 4개) | [stage3-link.txt](measurements/stage3-link.txt) |
| 21 | 함정 — 이름 오타 · Reimport · Atlas · flipX | 목록에서 선택해 오타 없음 · 노멀 맵을 다시 고쳐 저장한 일 없음(Reimport 불필요) · Atlas는 #3-3에서 `_NormalMap` 페이지 확인 |
| 22–24 | 전역 조명 · Distance · 밤 장면 개념 | README 해석 |
| 25 | 4-1 밤 장면 · GameObject → Light → Spot Light 2D · Test Light · Radius 4 · Intensity 1.5 · 플레이어 왼쪽 | 0.25 / 0.20 · 4-1-*.jpg 3장 |
| 26 | 4-2 Disabled 찾기 → Inspector에서 Accurate · 1 → 4-2 다시 ✓ | 1회차 ⚠ 2개 → 2회차 전부 ✓ · [stage4-light.txt](measurements/stage4-light.txt) · 4-2-*.jpg 3장 |
| 27 | 4-3 끄기 ↔ 켜기 · 편집 중 씬 뷰 · Play 중 마우스 / N / 휠 | 4-3 Disabled ↔ Accurate · 씬 뷰 GIF · 마우스 추적 · 휠 1 → 1.25 → 1.00 · Stop 후 원복 확인. **N 키는 자동 입력이 Input System에 전달되지 않아 미확인** (4-3 메뉴로 같은 전환 확인) |
| 28 | 함정 — 조명 | Point Light 2D 메뉴 없음 확인(Spot Light 2D 사용) · 기본값 Disabled 확인 |
| 29–30 | 5-1 측정 #3 (적 나온 뒤 · Game 뷰 1920×1080 · Unity 창 맨 앞) · 입체감 해석 | 플레이어 0.0 → 19.7 · 적 0.0 → 27.1 · [measure3-game-run2.txt](measurements/measure3-game-run2.txt) |
| 31–32 | #3-2 비용 · #3-3 메모리 | ⓑ→ⓓ DrawCalls +5 · SetPass +2 · +3.9 MB · 노멀 맵 +148.4 KB · Atlas `_NormalMap` 페이지 |
| 33 | 5-2 README 캡처 · 5-3 체크포인트 · Stop → Ctrl+S → 커밋 · GIF | Captures/week7_normalmap_before_after.png · [checkpoint.txt](measurements/checkpoint.txt) 경고 0개 · [GIF](screenshots/week7_light_move.gif) |
| 34 | 오늘의 질문에 답하기 | README 표 |
| 35 | GitHub 업로드 — 요약 3줄 · #1·#2·#3 표 · 그림 3장 · GIF · 학번/이름/측정 일시/Game 뷰 | README 상단 제출 기록표와 각 절 |
| 36 | 핵심 정리 | README 요약 · 질문 답 |

## PDF와 다르게 나온 부분 (실측 그대로 기록)

- Unity 6.6에서 `Assets → Import Package → Custom Package`는 `Assets → Import Asset Package...`로 이름이 바뀌어 있다. 같은 기능이다.
- PDF 예시의 플레이어 · 적은 기사 · 슬라임이지만, 이 프로젝트는 5주차에 직접 만든 **로봇 · 드론**을 쓴다. 그래서 파일 이름이 `player_robot_n.png`, `enemy_drone_n.png`이고 #2 · #3 수치가 예시와 다르다. 저장 폴더(`CG2Week5/MyArt/Characters`, `CG2Week4/Art`)와 방법 · 설정은 PDF와 같다.
- 2-2 스튜디오가 Sprite Atlas에 묶인 플레이어 그림의 아틀라스 텍스처를 자동으로 불러와, 스튜디오의 ① 그림 고르기 칸에서 원본 PNG를 직접 골랐다.
- 기사 C 점수 19.8 (PDF 20.0). #3 비용 절대값 · 차이(+5 / +3.9 MB)와 타일 노멀 맵 포맷(RGBA32)이 PDF와 다르다. PDF가 안내하는 대로 같은 측정 안의 차이로 해석했다.
- 제공 도구 Console의 `Game 뷰 1038×1114` 표기는 에디터 창 크기다. 실제 Game 뷰는 Full HD 1920×1080 · Play Focused로 설정했다.
- HTML(`7주차_normalmap(통합).html`)은 개념 보조 자료로 확인만 했다.
