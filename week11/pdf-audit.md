# 11주차 PDF 대조표

[실습 결과](README.md) · 기준: 「11주차 Shader Graph 응용 - 소멸 연출(수정됨).pdf」 35쪽

| PDF 쪽 | 요구/학습 항목 | 수행 · 증거 |
|---|---|---|
| 1–3 | 목표 · 목차(단계 1~6) · 오늘의 질문 5개 | README 「오늘의 질문에 답하기」에 실측으로 답함 |
| 4 | 10주차 상태 Ctrl+S → Custom Package 임포트 → 메뉴 11 + 되돌리기 2 + 막혔을 때 2 · Missing signature → Import | `File → Save` 후 `Assets → Import Asset Package...`(Unity 6.6 메뉴명) · [확인 창](screenshots/0-import-missing-signature.jpg) · 메뉴 15개 확인 · 막혔을 때 메뉴는 쓰지 않음 |
| 5 | 1-1 측정 #1 (Play 중) | 1프레임(24 ms)에 100% → 0% · onDeath 1번 · [원문](measurements/measure1-setactive.txt) |
| 6–8 | UV로 만든 무늬 · Step · 투명/잘라 내기/디졸브 | README 요약 · 해석 |
| 9 | 1-2 비교 | 99.9% / 41.8% / 41.8% · 원래 색 0.0% / 0.2% / 100.0% · ⓒ = ⓓ 0픽셀 · [원문](measurements/compare1-2.txt) · [그림](screenshots/week11_compare_alpha_clip_dissolve.png) |
| 10 | (직접) CG2Week11/Shaders 폴더 · SG_HitFlash Ctrl+D → SG_Dissolve → 새 폴더 · 더블클릭 → Graph Settings → Alpha Clipping ✓ | `Assets/CG2Week11/Shaders/SG_Dissolve.shadergraph` · [Alpha Clipping](screenshots/2-0-graph-settings-alpha-clipping.jpg) · 원본 SG_HitFlash는 그대로 |
| 11 | (직접) 속성 2개(DissolveAmount Slider 0~1 · 0 / NoiseScale 40) · 노드 4개(UV · Simple Noise · Step · Multiply) · Save Asset | [DissolveAmount](screenshots/2-0-dissolveamount-slider.jpg) · [NoiseScale](screenshots/2-0-noisescale-40.jpg) · [2단계 그래프](screenshots/2-0-shader-graph-step2.jpg) |
| 12 | 2-1 디졸브 그래프 검사 | 13줄 모두 ✓ · 0.5 → 41.8% · [원문](measurements/stage2-1-graph.txt) |
| 13 | (직접) CG2Week11/Materials 폴더 · M_HitFlash Ctrl+D → M_Dissolve → 새 폴더 · Shader → SG_Dissolve · DissolveAmount 0 → 1 → 0 | `Assets/CG2Week11/Materials/M_Dissolve.mat` · FlashColor (4, 4, 4) 유지 · [슬라이더 0.5 미리보기](screenshots/2-0-m-dissolve-slider-0.5.jpg) |
| 14 | 2-2 측정 #2 (Remap 전) | 0.5 → 42% · 0.8부터 0% · [원문](measurements/measure2-before-remap.txt) · [그림](screenshots/week11_dissolve_steps_before_remap.png) |
| 15 | Remap 개념 · 공식 문서 식 | README 해석 |
| 16 | (직접) Remap 노드 · In ← DissolveAmount · In Min Max (0, 1) · Out Min Max (0.10, 0.70) · Out → Step Edge · 저장 → 2-2 다시 | [Remap 그래프](screenshots/2-2-shader-graph-remap.jpg) · 0.5 → 71% · [원문](measurements/measure2-after-remap.txt) · [그림](screenshots/week11_dissolve_steps_after_remap.png) |
| 17 | 함정: Remap 기본값 (−1, 1) | 기본값 (−1, 1)을 (0, 1)로 바꿔서 넣음 (함정은 재현하지 않음 — PDF도 값만 보여 줌) |
| 18–20 | 빛나는 경계 · Step/Smoothstep · Emission과 HDR | README 해석 |
| 21 | (직접) EdgeWidth(Slider 0~0.3 · 0.08) · EdgeColor(HDR · (1, 0.42, 0.08)) · Subtract · Smoothstep · One Minus · Lerp(새것) → Base Color · M_Dissolve 슬라이더로 확인 | [EdgeWidth](screenshots/3-0-edgewidth-slider.jpg) · [EdgeColor](screenshots/3-0-edgecolor-hdr-orange.jpg) · [최종 그래프](screenshots/3-0-shader-graph-step3-final.jpg) · [2-1 다시](measurements/stage3-2-1-graph-edge.txt) |
| 22 | 3-1 측정 #3 ① 두께 ② 움직임 | 15.0% (0.08) · 남은 픽셀 58.2% 그대로 · 0.3의 빛 → 0.6에서 100.0% 지워짐 · [원문](measurements/measure3-edge.txt) · [그림](screenshots/week11_edge_moves.png) |
| 23 | 3-1 ③ 밝기 · (직접) EdgeColor Intensity 3 → Project 창에서 다른 것 클릭 | 조명 밖 71 → 177 · [HDR 창](screenshots/3-1-edgecolor-intensity-3.jpg) · [Inspector](screenshots/3-1-m-dissolve-inspector.jpg) · 저장값 (8, 3.36, 0.64) |
| 24 | 죽는 순간 순서 · unscaledDeltaTime vs deltaTime | README 해석 · 코드에 `Time.deltaTime` |
| 25 | 4-1 적에 M_Dissolve 적용 → Ctrl+S | Enemy 프리팹 1 · `File → Save` · 플레이어는 M_HitFlash 그대로 |
| 26 | (직접) EnemyAI 고치기 · using System.Collections | [diff](measurements/enemyai-health-diff.txt) — PDF 코드 그대로 · 컴파일 오류 0 |
| 27 | 4-2 측정 #4 | 0.8초 · 1.00에 풀로 · 물리 죽는 프레임부터 꺼짐 · [원문](measurements/measure4-death-dissolve.txt) · [그림](screenshots/week11_death_frames.png) |
| 28 | 공유 · 복사본 · MPB | README 해석 |
| 29 | 5-1 측정 #5 | 0.76 / 0.37 / 0.00 / 0.37 · onDeath 1번 · +30 · 5/5 → 1/5 · [원문](measurements/measure5-many.txt) |
| 30 | 5-2 측정 #6 (EnemyAI만 고친 상태) | 죽은 채 나온 적 36마리 ⚠ · 사용 중 37 ≠ 실제 1 · [원문](measurements/measure6-pool-enemyai-only.txt) |
| 31 | (직접) Health 한 줄 `void OnEnable(){_hp=maxHp;_dead=false;}` | [diff](measurements/enemyai-health-diff.txt) · 5-2 다시 66 · 25 · 1 = 1 ✓ · [원문](measurements/measure6-pool-with-health.txt) |
| 32 | 6-1 스타일 비교 · 응용 C(Posterize) | 화염 · 마법 · 재 [그림](screenshots/week11_styles.png) · [원문](measurements/compare6-1-styles.txt) · 응용 C는 PDF가 실습 단계로 지시하지 않아 하지 않음 |
| 33 | 6-2 체크포인트 · File → Build Profiles → Web → Switch Platform → Build And Run | [checkpoint.txt](measurements/checkpoint.txt) 경고 0개 · Web 프로필 이미 Active([화면](screenshots/6-2-build-profiles-web.jpg)) → Build And Run |
| 34–35 | 오늘의 질문 · 과제(스타일 하나 이상 · README 전 · 중 · 후 그림 · 그래프 · 값 · 고른 이유) · 핵심 정리 | README 「고른 스타일과 값」 · 「소멸 전 · 중 · 후」 · 「Shader Graph 창」 |

## PDF와 다르게 나온 부분 (실측 그대로 기록)

- Unity 6.6에서 `Assets → Import Package → Custom Package`는 `Assets → Import Asset Package...`로 이름이 바뀌어 있다.
- 측정 #1 1프레임 24 ms(PDF 21 ms) — 프레임 시간은 PC마다 다르다. 100% → 0%는 같다.
- 1-2 · 2-1 진행도 0.5 남은 픽셀 41.8%(PDF 30.7%). 원래 색 비율 0.0% / 0.2% / 100.0%와 ⓒ = ⓓ 0픽셀은 PDF와 같다.
- 측정 #2 Remap 전 0.5 → 42%(PDF 31%), 0.8부터 0%(PDF 0.7부터). 이 PC의 Simple Noise 값이 PDF보다 조금 위로 퍼져 있어 측정 도구는 Out Min Max **(0.20, 0.80)**을 권장했다. PDF 16쪽의 입력값 **(0.10, 0.70)**을 그대로 썼고(패키지의 정답 그래프도 같은 값), 그래서 Remap 후 0.5 → 71%(PDF 59%) · 1.0 → 4%(PDF 0%)가 나왔다. 2-1 다시의 마지막 줄 「진행도 1 → 4.3% ⚠」가 이 때문이다 — 연결이 틀린 것은 아니다(Multiply → Alpha 연결 확인). 게임에서는 진행도 1 직후 풀로 돌아가 꺼지므로 조각이 남아 보이지 않는다(측정 #4 꺼짐 807 ms).
- 측정 #3 빛나는 픽셀 15.0%(PDF 19.8%) · 남은 픽셀 58.2%(PDF 59.1%) · 밝기 표 조명 밖 71 → 177(PDF 69 → 179). 0.3의 빛 → 0.6에서 100.0% 지워짐은 같다.
- 4-1 `씬의 적` 0(PDF 6) — 이 씬은 적이 Play 중 스포너로 생기므로 Stop 상태 씬에는 적이 없다. Enemy 프리팹에 적용됐다(`m_Materials` = M_Dissolve guid).
- 측정 #4 남은 픽셀 25% 지점 96.8%(PDF 91.0%) · 50% 지점 68.7%(PDF 53.3%) — Remap 결과 차이와 같은 이유. 0.8초 · 1.00에 꺼지고 풀로 가는 것은 같다.
- 측정 #6(EnemyAI만) 32에서 막힘 · 죽은 채 나온 적 36마리(PDF 35 · 28마리) — 스포너 타이밍에 따라 다르다. Health까지 고친 뒤 66 · 25 · 1 = 1은 PDF와 같다.
- 2단계 노드는 Spacebar(Create Node)로 만들었다. 3단계에서 Blackboard의 EdgeWidth · EdgeColor를 끌어다 놓는 것이 이 Mac에서 놓이지 않아, 같은 속성 노드를 Create Node 창의 **Properties → Property: EdgeWidth / EdgeColor**로 놓았다(결과 노드는 같다).
- SG_Dissolve와 M_Dissolve를 새 폴더로 끌어 옮기는 중 한 번씩 잘못 끌려 CG2Week10/Shaders 폴더와 M_HitFlash가 옮겨졌다 — Project 창에서 바로 원래 자리로 되돌렸고, 10주차 파일은 바뀌지 않았다(git 상태로 확인).
- HTML(`11주차_dissolve.html`)과 패키지의 `Answers/*.cs.txt`는 열지 않고 쓰지 않았다. 코드는 PDF 26 · 31쪽대로 고쳤다.
