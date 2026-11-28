# 10주차 PDF 대조표

[실습 결과](README.md) · 기준: 「10주차 Shader Graph 기초 - 피격 효과(수정됨).pdf」 40쪽

| PDF 쪽 | 요구/학습 항목 | 수행 · 증거 |
|---|---|---|
| 1–3 | 목표 · 목차 · 오늘의 질문 5개 | README 「오늘의 질문에 답하기」에 실측으로 답함 |
| 4 | 8주차 상태 Ctrl+S → Custom Package 임포트 → 메뉴 11 + 되돌리기 2 + 막혔을 때 2 · Missing signature → Import | `File → Save` 후 `Assets → Import Asset Package...`(Unity 6.6 메뉴명) · [확인 창](screenshots/0-import-missing-signature.jpg) · 메뉴 15개 확인 · 막혔을 때 메뉴는 쓰지 않음 |
| 5 | 1-1 측정 #1 (Play 중) | color (1,1,1) → (1,1,1) · 바뀐 픽셀 0.0% · [원문](measurements/measure1-color-flash.txt) |
| 6–8 | 곱하는 색 · 스크립트/셰이더 분담 · Vertex/Fragment | README 요약 · 오늘의 질문 |
| 9 | (직접) Shaders 폴더 → Create → Shader Graph → URP → Sprite Lit Shader Graph · SG_HitFlash · 더블클릭 | `Assets/CG2Week10/Shaders/SG_HitFlash.shadergraph` |
| 10–11 | 1-2 그래프 검사 · Name과 Reference | 파일 · Sprite Lit · 컴파일 ✓ · [원문](measurements/stage1-2-graph.txt) |
| 12 | (직접) Blackboard + → MainTex · FlashColor(흰색) · FlashAmount(Slider 0~1 · 0) | [MainTex](screenshots/1-3-maintex-reference.jpg) · [FlashColor 흰색](screenshots/1-3-flashcolor-default-white.jpg) · [FlashAmount](screenshots/1-3-blackboard-flashamount-slider.jpg) · Reference 모두 `_` + Name (Reset Reference 불필요) |
| 13–14 | Lerp · 그래프 = 픽셀 계산식 | README 해석 |
| 15 | (직접) Spacebar 노드 · 연결 여섯 개 · Save Asset | [2단계 그래프](screenshots/2-0-shader-graph-step2.jpg) |
| 16 | SG_HitFlash 클릭 → Inspector View Generated Shader → 코드 찾기 | [Inspector](screenshots/2-0-sg-hitflash-inspector-srp-compatible.jpg) → View Generated Shader(VS Code로 열림) · Lerp · BaseColor · NormalTS · Alpha 줄 [발췌](measurements/generated-shader-excerpt.txt) — 코드는 직접 고치지 않음. 3단계 뒤에 열어 NormalTS 줄까지 있다 |
| 17 | 2-1 속성 검사 (2단계만: 3 ✓ + 2 ℹ) | [원문](measurements/stage2-1-properties.txt) |
| 18–19 | 2-2 측정 #2 · Linear 해석 | 차이 0.000 ~ 0.001 · T 0.5 → 213 · [원문](measurements/measure2-lerp.txt) |
| 20 | 3-1 측정 #3 | 조명 밖 96 → 193 → 255 · [원문](measurements/measure3-dark-flash.txt) |
| 21 | HDR · Intensity 개념 | README 해석 |
| 22 | (직접) FlashColor HDR · NormalMap(Normal Map) · Sample Texture 2D Type Normal · RGBA → Normal (Tangent Space) · Save Asset → 2-1 다시 ✓ | [HDR](screenshots/3-0-flashcolor-mode-hdr.jpg) · [NormalMap](screenshots/3-0-normalmap-mode-normal-map.jpg) · [최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg) · [2-1 모두 ✓](measurements/stage3-2-1-properties-hdr-normal.txt) |
| 23–24 | 함정 ①~④ · 그래프/셰이더/머티리얼 차이 | README 해석 (함정은 재현하지 않음 — PDF도 "일부러 틀리게 만들어 잰 값") |
| 25 | (직접) Materials 폴더 · SG_HitFlash 우클릭 → Create → Material · M_HitFlash · Intensity 2 · Flash Amount 0 → 4-1 | [HDR 창](screenshots/4-1-hdr-color-intensity-2.jpg) · [Inspector](screenshots/4-1-m-hitflash-inspector.jpg) · [4-1 ✓](measurements/stage4-1-material.txt) |
| 26 | 4-2 적용 · Stop 상태 슬라이더 0 → 1 → 0 · 4-1 확인 | [원문](measurements/stage4-2-apply.txt) · [0](screenshots/4-2-flash-amount-0-scene.jpg) / [1](screenshots/4-2-flash-amount-1-scene.jpg) · [되돌림 Inspector](screenshots/4-2-flash-amount-back-0-inspector.jpg) · [4-1 다시](measurements/stage4-2-after-slider-4-1.txt) |
| 27 | 4-3 측정 #4 | 55 / 107 → 55 / 107 · 입체감 20.6 → 20.6 · [원문](measurements/measure4-material-swap.txt) |
| 28–30 | 값 넣는 방법 · 공식 문서 · UnityPerMaterial | README 해석 |
| 31 | (직접) HitReceiver.cs ①~⑤ | [diff](measurements/hitreceiver-diff.txt) — PDF diff 그대로 · 컴파일 오류 0 |
| 32 | 5-1 측정 #5 (캡처) | 0.0% → 100.0% · 약 125 ms · [원문](measurements/measure5-hit-signal.txt) · [week10_hit_before_after.png](screenshots/week10_hit_before_after.png) |
| 33 | 직접 쏴 보기 — WASD로 다가가 확인 | [GIF](screenshots/week10_hit_flash.gif) (직접 플레이 · 녹화) |
| 34 | 함정 ⑤ deltaTime | 코드에 unscaledDeltaTime 사용 · 측정 #5에서 게임 정지 중 0으로 돌아옴 |
| 35–36 | 5-2 측정 #6 · DrawCalls만 보면 안 되는 이유 | [원문](measurements/measure6-cost.txt) |
| 37 | Stop → Ctrl+S → 5-3 체크포인트 | [checkpoint.txt](measurements/checkpoint.txt) 경고 0개 |
| 38–40 | 이론 정리 · 오늘의 질문 · README(요약 3줄 · #1 · #3 · #5 · #6 표 · 전후 그림 · Shader Graph 창 · 짧은 GIF) · 핵심 정리 | README 전체 |

## PDF와 다르게 나온 부분 (실측 그대로 기록)

- Unity 6.6에서 `Assets → Import Package → Custom Package`는 `Assets → Import Asset Package...`로 이름이 바뀌어 있다.
- 측정 #1 평균 밝기 74(PDF 136) — 가장 가까운 적의 그림과 그 자리 조명이 다르다. 바뀐 픽셀 0.0%는 같다.
- 측정 #2 T 0 화면 값 133(PDF 126) · T 0.5 → 213(PDF 210). 차이 칸은 PDF처럼 모두 0.000 ~ 0.001이다.
- 측정 #3 플래시 없음 144 / 79 / 46(PDF 134 / 73 / 44) 등 조금 다르고, 조명 밖 96 → 193 → 255는 PDF와 같다.
- 측정 #4 DrawCalls 55(PDF 67) · 입체감 20.6(PDF 24.7). 바꾸기 전후가 같다는 결과는 PDF와 같다.
- 측정 #5 바뀐 픽셀 100.0%(PDF 96.4%) · 평균 89 → 243(PDF 136 → 255) · 약 125 ms · 69프레임(PDF 119 ms · 23프레임, 프레임 수는 PC 속도에 따라 다르다고 도구가 안내).
- 측정 #6 `SRP Batcher 호출` 칸이 이 PC(Mac · Metal 에디터)에서는 모든 줄 0이다. URP 에셋의 SRP Batcher는 켜져 있다(`m_UseSRPBatcher: 1`). DrawCalls · SetPass · 새 머티리얼 칸은 PDF와 같은 관계(ⓑ = ⓔ, ⓓ DrawCalls 감소, ⓒ SetPass +2, ⓔ 머티리얼 +20)다.
- 4-2 `씬의 Player · Enemy` 1(PDF 7) — 이 씬은 적이 Play 중 스포너로 생기므로 Stop 상태 씬에는 Player 하나만 있다. Enemy는 프리팹에 적용됐다.
- M_HitFlash는 선택한 SG_HitFlash가 있는 Shaders 폴더에 만들어져서, PDF 경로(`Assets/CG2Week10/Materials`)로 Project 창에서 끌어 옮겼다.
- HTML(`10주차_shader_graph.html`)과 `10주차_HitReceiver.cs`는 참고 자료로 확인만 했다. 스크립트는 PDF 31쪽 diff대로 고쳤다(`if (_mat != null)` 포함).
