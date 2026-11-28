# 8주차 PDF 대조표

[실습 결과](README.md) · 기준: 「8주차 2D 라이트와 그림자(수정됨).pdf」 32쪽

| PDF 쪽 | 요구/학습 항목 | 수행 · 증거 |
|---|---|---|
| 1–3 | 목표 · 목차 · 오늘의 질문 4개 | README 「오늘의 질문에 답하기」에 실측으로 답함 |
| 4 | 7주차 상태 Ctrl+S → Custom Package 임포트 → 메뉴 17+3 · Missing signature → Import | `File → Save` 후 `Assets → Import Asset Package...`(Unity 6.6 메뉴명) · [확인 창](screenshots/0-import-missing-signature.jpg) · 메뉴 20개 확인 · 컴파일 오류 0 |
| 5 | 1-1 측정 #1 (Play 중) | 명암 폭 8 · 바닥 2.8% · 벽 8.6% · [원문](measurements/measure1-week7-screen.txt) |
| 6 | 화면 값 = 그림 × 빛 · Blend Mode Multiply | README 해석 · [Renderer2D Light Blend Styles](screenshots/5-1-renderer2d-render-scale.jpg) |
| 7 | 1-2 Stop 상태에서 다시 칠하기 · Backup · Apply Scene Tone 끔 | 48.1% / 36.7% · `Assets/CG2Week8/Backup/` · [CG2 Theme](screenshots/1-2-cg2-theme-scene-tone-off.jpg) |
| 8 | (직접) 전역 조명 두 개 Color · Intensity → 1-3 검사 | 115,140,255 · 0.06 / 178,199,255 · 0.15 · Inspector 화면 4장 · 1-3 전부 ✓ |
| 9 | 1-4 측정 #2 | 1.00 → 115 … 0.06 → 222 · [원문](measurements/measure2-ambient.txt) |
| 10 | 점 조명 · 부채꼴 조명 개념 | Torch(360°) · Street Lamp(20°/100°) |
| 11 | 2-1 먼저 → ⚠ 6개 → (직접) Torch 값 → 2-1 다시 ✓ | [stage2-lights.txt](measurements/stage2-lights.txt) · 2-1-*.jpg 3장 |
| 12 | 2-2 가로등 · 2-3 투사체 불빛 | stage2-lights.txt |
| 13–15 | 2-4 측정 #3 · 색 대비 · 7주차와 그림 비교 | 명암 폭 8 → 128 · 55.3% · 71.0% · 따뜻한 50.6% / 푸른 1.3% · [원문](measurements/measure3-lights.txt) · week8_before_after.png |
| 16 | 2D 그림자 원리 · Casting Source 종류 | README 해석 |
| 17 | 3-1 기둥 6개 · 70칸 | stage3-shadow.txt |
| 18 | (직접) Tilemap_Wall → Add Component → Shadow Caster 2D → Play로 확인 | [검색](screenshots/3-0-add-component-search.jpg) · [추가](screenshots/3-0-shadow-caster-added-tilemapcollider.jpg) · [Play 그림자 없음](screenshots/3-0-play-no-shadow.jpg) |
| 19 | 3-2 ⚠ (TilemapCollider2D · 도형 0) · #4 0.0% | [고치기 전 #4](measurements/measure4-before-fix.txt) · stage3-shadow.txt |
| 20–21 | (직접) Casting Source → CompositeCollider2D · 조명 Shadows ✓ · Strength 1 → 3-2 ✓ (도형 28) | 3-2-*.jpg 5장 · stage3-shadow.txt |
| 22 | 3-3 측정 #4 | 6.6% · 88 → 37 · 58% · [고친 뒤 #4](measurements/measure4-after-fix.txt) |
| 23 | 그림자 방향 · 거리 개념 | README 해석 |
| 24 | 4-1 랜턴 · Play 중 WASD 기둥 사이 · 기둥에 붙기 · K · L | 랜턴 값 확인 · WASD · K · L은 자동 입력이 Input System에 전달되지 않아 **직접 플레이 · 녹화**로 확인 ([GIF](screenshots/week8_walk_pillars.gif) · [K · L 장면](screenshots/4-1-play-walk-k-l-keys.png)) |
| 25 | 4-2 측정 #5 | 178~180° · 11.3% / 3.7% / 1.0% · [원문](measurements/measure5-direction.txt) |
| 26 | 4-3 두 번(켠 상태로 끝) · 랜턴 Softness Play 중 변경 | 끔 → 켬 화면 2장 · Softness 0 / 1 → 0.3 |
| 27 | 웹 · 모바일 부담 · Render Scale 0.5 · Light Batching Debugger | Renderer2D Inspector · Light Batching Debugger Batch 0 · 1 화면 |
| 28–30 | 5-1 측정 #6 (Unity 창 앞) · 조명 하나 · 그림자 하나 · 어디에 켤까 | 일반 +2/+2/0/0 · 그림자 +8/+20/+2장/+3.95 MB · [원문](measurements/measure6-cost.txt) |
| 31 | 5-2 README 캡처 · 5-3 체크포인트 · Stop → Ctrl+S → 커밋 | week8_before_after.png · [checkpoint.txt](measurements/checkpoint.txt) 경고 0개 |
| 32 | README — 요약 3줄 · #1 · #3 · #4 · #6 표 · week8_before_after.png · 기둥 사이 걷는 GIF | README 상단 · [week8_walk_pillars.gif](screenshots/week8_walk_pillars.gif) |

## PDF와 다르게 나온 부분 (실측 그대로 기록)

- Unity 6.6에서 `Assets → Import Package → Custom Package`는 `Assets → Import Asset Package...`로 이름이 바뀌어 있다.
- 측정 #3 ⓑ 밝은 쪽 38(PDF 37) → 명암 폭 9(PDF 8), ⓐ → ⓒ 71.0%(PDF 71.3%).
- 측정 #6 절대값은 PDF와 다르고(ⓐ DrawCalls 11 vs 14 등), 조명 하나 · 그림자 하나 증가분은 PDF와 같다.
- 제공 도구의 `Game 뷰 1038×1114` 표기는 에디터 창 크기다. 실제 Game 뷰는 Full HD 1920×1080 · Play Focused.
- HTML(`cg2_w8_lights_shadows.html`)은 개념 보조 자료로 확인만 했다.
