# 12주차 PDF 대조표

[실습 결과](README.md) · 기준: 「12주차 절차적 이펙트와 파티클(수정됨).pdf」 38쪽

| PDF 쪽 | 요구/학습 항목 | 수행 · 증거 |
|---|---|---|
| 1–3 | 목표 · 흐름(단계 1~5) · 오늘의 질문 5개 | README 「오늘의 질문에 답하기」에 실측으로 답함 |
| 4 | 11주차 상태 저장 → Import Asset Package → 메뉴 12 + 되돌리기 2 + 막혔을 때 3 · Missing signature → Import | `Assets → Import Asset Package...` · [확인 창](screenshots/0-import-missing-signature.jpg) · 1-1 ~ 5-2 12개 · 되돌리기 2 · 막혔을 때 **2**(아래 참고) · 막혔을 때 메뉴는 쓰지 않음 |
| 5–6 | 극좌표 · Sine · Time · Rotate · Remap | README 요약 · 해석 |
| 7 | 1-1 마법진 시작 그래프 | 속성 6개 · Time × Speed → Rotate · [원문](measurements/stage1-1.txt) |
| 8 | (직접) 링 노드 6개 · Save Asset | [링 그래프](screenshots/1-1-ring-graph.jpg) |
| 9 | 1-2 검사 (링) | 18.3% · 0.80 · 두께 0.130 · 마디 0 · 텍스처 0장 · [원문](measurements/check1-2-ring.txt) · [그림](screenshots/week12_circle_check.png) |
| 10 | (직접) 마디 노드 4개 · 맥동 노드 4개(Step Edge 0 · Remap 0.4 ~ 1) → 1-2 다시 | [최종 그래프](screenshots/1-2-magic-circle-graph-final.jpg) · 9.0% · 마디 8 · Sine ✓ · 텍스처 0장 · [원문](measurements/check1-2-final.txt) |
| 11 | 함정 두 개 (Step Edge 1 · × 6.28 빠짐) | Edge 0 · × 6.28로 넣음 (함정은 재현하지 않음) |
| 12 | 1-3 측정 #1 (Play 중) | 45.0°/초 · 2.12초 · 0.37 · [원문](measurements/measure1-magic-circle.txt) · [게임 화면](screenshots/1-3-play-magic-circle.jpg) |
| 13 | 파티클 · 모듈 · 머티리얼 4개 | README 해석 |
| 14 | 2-1 실험대 · (직접) ① ~ ④ 바꿔 보기 → Rate 20 · Lifetime 1 · Burst 없음 | [원문](measurements/stage2-1-lab.txt) · [①](screenshots/2-1-1-main-lifetime1-speed2-size025.jpg) [②](screenshots/2-1-2-rate20.jpg) [③](screenshots/2-1-3-lifetime2.jpg) [④ 0.3초](screenshots/2-1-4-burst20-0.3s.jpg) [④ 1.8초](screenshots/2-1-4-burst20-1.8s-gone.jpg) [끝](screenshots/2-1-5-reset-rate20-lifetime1.jpg) |
| 15 | 2-2 측정 #2 | Ⓐ ~ Ⓔ PDF와 같은 값 · 내 실험대 = Ⓐ · [원문](measurements/measure2-rate-burst.txt) · [그림](screenshots/week12_rate_vs_burst.png) |
| 16 | 3-1 FX_Explosion 뼈대 (부모 1.6 · Destroy + 빈 층 3) | [원문](measurements/stage3-1-skeleton.txt) |
| 17 | (직접) 곡선 모듈 · Flash 값 | [Flash](screenshots/3-1-flash-size-color-over-lifetime.jpg) — Lifetime 0.12 · Size 2.4 · FFF2CC · Max 10 · Burst 0초 1 · Shape 끔 · 0.6 → 1.3 · 알파 255 → 0 |
| 18 | (직접) Debris 값 | [Speed Modifier](screenshots/3-1-debris-speed-modifier-curve.jpg) · [Size](screenshots/3-1-debris-size-over-lifetime.jpg) · [Color](screenshots/3-1-debris-color-over-lifetime.jpg) · [Renderer](screenshots/3-1-debris-renderer-stretched.jpg) |
| 19 | (직접) Smoke 값 · 프리팹 Save | [Size](screenshots/3-1-smoke-size-over-lifetime.jpg) · [Color](screenshots/3-1-smoke-color-over-lifetime.jpg) · [Noise](screenshots/3-1-smoke-noise.jpg) · 프리팹 파일에서 값 확인 |
| 20 | 3-2 측정 #3 | [원문](measurements/measure3-explosion-layers.txt) · [그림](screenshots/week12_explosion_layers.png) |
| 21 | 섬광 224 · HDR · 13주차 Bloom(진도상 패스) | 섬광 최대 225 · 체크포인트 [13주차] 섬광 HDR 4.0 ✓ · Bloom은 하지 않음 |
| 22 | Trail Renderer 개념 | README 해석 |
| 23 | (직접) Projectile 프리팹에 Trail Renderer · 값 · 프리팹 Save | [Inspector](screenshots/4-0-projectile-trail-renderer.jpg) · [그라디언트](screenshots/4-0-trail-color-gradient.jpg) · 프리팹 파일: widthMultiplier 0.12 · 키 (0, 1) (1, 0) · m_Time 0.15 · MinVertexDistance 0.05 · (1, 0.949, 0.6, 1) → (1, 0.502, 0.102, 0) · M_FX_Trail · FX · −1 |
| 24 | 4-1 측정 #4 (원래 코드) | 30 · 10 · 긴 선 11발 · 5.22 · 0 ms · [원문](measurements/measure4-trail-before.txt) · [그림](screenshots/week12_trail_long_line_before.png) |
| 25 | (직접) Projectile Init · Retire → 4-1 다시 | README 코드 · 0발 · 0.18 · 152 ms · [원문](measurements/measure4-trail-after.txt) |
| 26 | 디졸브 경계와 파티클 (CPU · GPU) | README 해석 |
| 27 | (직접) EnemyAI 다섯 곳 → 4-2 → Ctrl+S | 다섯 곳 그대로 · [4-2 원문](measurements/stage4-2-enemy-embers.txt) · 씬 저장(아래 참고) |
| 28 | 4-3 측정 #5 | 불씨 최대 25 · 802 ms · 최대 39 · 10마리 → 10개 — PDF와 같다 · [원문](measurements/measure5-death-fx.txt) |
| 29–30 | Profiler 읽기 · GC Alloc · 흔한 실수 Ⓐ Ⓑ | README 해석 |
| 31 | 5-1 측정 #6 ① | Ⓐ 400 B · 1.83 ms · Ⓑ 2640 B · [원문](measurements/measure6-profiler-run1.txt) · [Profiler](screenshots/5-1-profiler-cg2-spawn-fx-hierarchy.jpg) |
| 32 | 측정 #6 ② 두 번 (Stop → Play → 5-1 다시) · Profiler 창 → CPU Usage → Hierarchy → CG2 Spawn FX | 2회 400 B · 2640 B 같음 · 시간 1.85 ms · [원문](measurements/measure6-profiler-run2.txt) · [Profiler 2회](screenshots/5-1-profiler-cg2-spawn-fx-run2.jpg) |
| 33 | 5-2 체크포인트 · File → Build Profiles → Web → Build And Run | [원문](measurements/check5-2-checkpoint.txt) 경고 0개 · Web 프로필 이미 Active([화면](screenshots/5-2-build-profiles-web.jpg)) → Build And Run → `BuildWebWeek12` 성공(82초) · 브라우저 실행 · 콘솔 오류 0([화면](screenshots/5-2-web-build-browser.jpg)) |
| 34 | 오늘의 질문 · 과제(전투 이펙트 1종 · README에 설정값 · Profiler 측정) · 13주차 Bloom(패스) | README 「오늘의 질문에 답하기」 · 과제 = 피격 불꽃 `FX_HitSpark`(Particle System 두 층) — README 「과제 기록」에 설정값 표 · Simulate 그림 · Profiler `CG2 Hit FX` 40 B · 0.394 ms([화면](assignment/screenshots/a-4-profiler-cg2-hit-fx.jpg)) |
| 35–38 | 기말보고서 ① ② · 기말고사(12/11) · 깃허브 주소 제출(12/17) | 12주차 실습 단계가 아님 — 따로 준비 |

## PDF와 다르게 나온 부분 (실측 그대로 기록)

- 메뉴의 (막혔을 때)는 **2개**(3단계 폭발 정답 값 · 4단계 정답 코드)였다. PDF 4쪽은 3개, 10쪽은 「(막혔을 때) 1단계 마법진 정답 그래프」를 말하지만 이 패키지 메뉴에는 없었다. 어느 것도 쓰지 않았다.
- 1-2 링 넓이 18.3%(PDF 18.2%) · 최종 9.0%(PDF 8.9%). 반지름 0.80 · 두께 0.130 · 마디 8 · 텍스처 0장은 같다.
- 측정 #1 어두움 ÷ 밝음 0.37(PDF 0.38) · 표본 767프레임 · 6 ms 간격(PDF 434프레임 · 10 ms) — 프레임 간격은 PC마다 다르다. 45.0°/초 · 2.12초는 같다.
- 2-1 ④에서 Looping을 껐으므로, 「끝나면 Rate 20 · Lifetime 1 · Burst 없음」으로 되돌릴 때 Looping도 다시 켰다(2-2 「내 실험대」가 Ⓐ와 같게 나와야 하므로). ④를 다시 보려고 Scene 창 재생 창이 사라졌을 때 Particle System의 `Open Editor...`(Particle Effect 창)에서 재생하고 닫았다.
- 3단계 곡선 값: Particle System Curves의 Edit Key는 곡선 배율(가장 큰 값)로 나눈 값을 받는다. Size over Lifetime 0.6 → 1.3은 배율 1.3에 왼쪽 키 0.6 ÷ 1.3 = 0.4615385, 0.5 → 1.6은 배율 1.6에 0.5 ÷ 1.6 = 0.3125로 넣어 PDF 값과 같게 했다.
- 측정 #3 섬광 0.1초 10.9%(PDF 11.3%) · 섬광 최대 225(PDF 224) · 파편 0.1초 235(PDF 234) · 연기 2.5% · 8.7%(PDF 2.6% · 8.8%) · 합친 0.5초 4.7%(PDF 4.8%). 곡선 끝 점을 옮길 때 접선이 Auto로 남아 곡선 가운데 모양이 조금 다르다. 파티클 수 31 · 39 · 38 · 22 · 8 · 1과 판정은 같다.
- Trail Width: 새 Trail Renderer의 Width 곡선은 점이 하나뿐이라, 배율을 0.12로 넣고 오른쪽 끝에 점을 추가(Add Key)한 뒤 Edit Key로 time 1 · value 0을 넣었다.
- 측정 #4(원래 코드) 긴 선 **11발 · 5.22유닛**(PDF 10발 · 4.32) — 쏜 30발 · 재사용 10발은 같다. 고친 뒤 0발 · 0.18은 같고 남은 시간 **152 ms**(PDF 154 ms).
- Projectile.cs: PDF 25쪽 표(Init: 몸 · 충돌 · **빛** 켜기 · Clear · emitting / Retire: 숨기기 · emitting = false · time초 뒤 반환)대로 쓰면서 세 가지를 더했다 — ① 빛은 자식 `Projectile Glow`의 Light2D(8주차) ② `_retired` 한 줄: 숨긴 총알은 사거리 밖에 멈춰 있어 Update가 매 프레임 Retire를 다시 불러 코루틴이 쌓이므로 한 번만 부르게 막았다 ③ 컴포넌트가 없을 때를 위한 null 확인. 꼬리를 지우고 줄어들게 하는 경로는 PDF와 같다.
- EnemyAI ⑤도 ③ ④와 같은 모양으로 `if (_embers != null)` · `if (deathFx != null)`을 붙였다(값이 있을 때 동작은 같다).
- 4-2 「씬에 미리 놓인 적」 **0마리**(PDF 6) — 이 씬은 적이 Play 중 스포너로 생겨서 Stop 상태 씬에 적이 없다(11주차와 같다). Enemy 프리팹에 Embers · deathFx가 붙었다.
- 4-2 뒤 Ctrl+S: 키보드 Cmd+S가 이 Mac(한글 입력 상태)에서 저장으로 먹지 않아 씬 파일이 바뀌지 않은 것을 빌드 전에 확인했다 → **File → Save** 메뉴로 저장(17:07, `CG2 Magic Circle` · `CG2 Particle Lab` 포함 확인). 측정 #1 ~ #6은 Play 중 열린 씬으로 쟀으므로 값에는 영향이 없다.
- 측정 #5 표의 시각은 3 · 201 · 399 · 700 · 843 · 1000 · 1500 · 2499 ms(PDF 5 · 399 · 701 · 998 · 1502 · 2502). 판정 불씨 최대 25 · 802 ms · 최대 39 · 10마리 → 10개는 같다.
- 측정 #6 Ⓐ GC Alloc 400 B(PDF ① 411 B, PDF ② 1회 400 B) · 시간 1.83 / 1.85 ms(PDF 2.97 ms) = 한 프레임의 11%(PDF 18%) — 시간은 PC마다 다르다. Ⓑ 2640 B는 같다. 게임만 0.84 KB(PDF 0.83) · FPS 194 / 232(PDF 166).
- 5-1 메뉴가 Profiler 창을 직접 열고 폭발 프레임을 골라 두었다(`Window → Analysis → Profiler`와 같은 창). 창에서 CPU Usage → Hierarchy → 검색 `CG2 Spawn FX`는 손으로 했다.
- HTML(`12주차_fx.html`)과 패키지의 `Answers` 파일은 실습에 쓰지 않았다. 코드는 PDF 25 · 27쪽대로 직접 고쳤다.
- 과제 측정 메뉴(`CG2 Lab → 12주차 과제`)는 패키지에 없어서 기록용으로 직접 만들었다(`Assets/CG2Week12Assignment/Editor/HitSparkLab.cs`). 이펙트를 만들지 않고, 측정 #3(Simulate 그림)과 측정 #6(Profiler 이름표를 프레임마다 모으기)과 같은 방식으로 재기만 한다. 이펙트는 수업 3단계처럼 FX_Explosion을 Duplicate해 Inspector에서, 코드는 4단계처럼 `Projectile.cs`에 직접 넣었다.
- 과제 측정 첫 시도에서 도구가 기록을 멈출 때 결과 출력까지 멈춰 결과가 나오지 않았다 → 도구를 고쳐 Stop → Play → 다시 20초 잰 값을 적었다(이펙트 · 게임 코드는 그대로).
