# 6주차 PDF 대조표

[실습 결과](README.md) · 기준: 「6주차 색공간과아트가이드(수정됨) (1).pdf」35쪽

| PDF 쪽 | 요구/학습 항목 | 구현·증거 |
|---|---|---|
| 1–3 | 목표·개념·진행 순서 | 색 공간 → 팔레트 → UI·폰트 → 틴트·전후 측정 → 테마·접근성 → 아트 가이드 |
| 4 | 제공 패키지 가져오기 | Assets/CG2Week6 원본 GUID 및 OFL 보존 |
| 5 | 적용 전 색 감사 | 초기 고유색 10·하드코딩 10, 최종 색 감사와 비교 |
| 6–7 | sRGB 저장값·선형 연산 | 측정 #1 해석, 최종 Linear |
| 8–11 | #1 10지점 Linear/Gamma·복귀 | measurements/colorspace.txt, 회색·라이트·알파·sRGB ON/OFF |
| 12–15 | 1·2·1·면적·4 조화 규칙·저장·검증 | MyPalette.asset, palette-comparison.txt, palette-studio.png |
| 16–19 | 버튼 5상태·포커스 링·Disabled·전후 | ui-*.png, Unity EventSystem 통합 검증, week5/6-colors.png |
| 20 | Galmuri11 Fallback·20개 폰트·동적 한글화 과제 | Galmuri11 SDF, LevelUpPanel/ShopPanel/HUD, korean-levelup.png |
| 21–22 | 틴트 곱셈·배경/개체 조명 분리 | Ground .70 / Wall .45, 배경 #BFD0FF / 개체 #EFF3FF |
| 23–24 | #2 100개×4방식×SRP ON/OFF·비용 해석 | tint-bench.txt, 최종 SRP ON 복구 |
| 25–28 | #3 세 상태×HUD/상점·2회·가독성·폰트 | game-compare-run1/2.txt, 제출 기록표 |
| 29 | T 테마·색 감사 하드코딩 변화 | theme-dungeon/forest.png, color-audit.txt |
| 30 | 실제 화면 원본/흑백/색약 | accessibility.png, Overlay UI 포함 |
| 31–32 | 7절 아트 가이드·스와치·최종 경고0 | ArtGuide.md, palette_swatch.png, checkpoint.txt |
| 33–34 | 최종 저장·GitHub README·기록표·캡처 | week06/README.md에 요약3줄·원문표·요구 화면 및 추가 증거 |
| 35 | 핵심 정리 | README 해석 및 ArtGuide 규칙 |

PDF는 캡처를 “4장”이라고 적으면서 전후2+테마2+접근성도 요구하므로 **다섯 종류 모두** 포함했다. #3-4만 교수자 시연(선택)으로 분류했다. 버튼은 좌표 연결 오류로 Unity 이벤트 통합 검증을 사용했으며 수동 마우스 검증으로 표기하지 않았다.

ZIP의 HTML 4개는 색 공간 수치·Gamma 포화·곱셈/덧셈·버튼 상태 개념 보조 자료로 확인했다. Unity 측정값은 HTML 근삿값으로 대체하지 않았다.
