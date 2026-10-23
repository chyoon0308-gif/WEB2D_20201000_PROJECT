# 3주차 PDF 33쪽 대조

2026-10-20 · 20201000 윤치혁. 본문 수치는 PDF 예시를 복사하지 않고 Unity 실행에서 기록했다.

| 쪽 | 요구/내용 | 수행 및 근거 |
|---|---|---|
| 1–2 | 제목, 목차 | 이번 기록 범위 확인 |
| 3–5 | Draw Call, 배칭, SRP의 의미 | README 기본 비교·분석에 명령 수와 상태 전환 차이 설명 |
| 6–7 | 기존 게임 Full HD, VSync OFF, SRP ON/OFF Stats | CSV 22:22:07 / 22:23:03, game-on/off 캡처 |
| 8–9 | Frame Debugger Enable, 동적 경로 관찰 | game-frame-off.jpg의 Draw Dynamic |
| 10 | 제공 스프라이트 임포트 | Characters64 / Enemies24 / Pickups12 / Projectiles12 =112 |
| 11 | 예제 Sprite Inspector | sprite-import.jpg, PPU64·Point·FullRect·Pivot(.5,.125) |
| 12 | DrawCallLab 패키지 임포트, 측정지표 | 원본 코드 동일성 확인, Console 원본 로그 발췌 |
| 13 | 제공 메뉴로 실습 씬 생성 | DrawCallLab.unity 및 초기 캡처 lab-initial.jpg |
| 14–15 | Count50 Single/Random SRP OFF | 2/2, 38/38 (DrawCalls/SetPass) |
| 16–17 | Count50 Single/Random SRP ON | 모두51/2, Stats/CSV |
| 18–19 | Frame Debugger ON/OFF 구조 | frame-random50-on/off.jpg, SRP Batch Details 50 |
| 20 | 배칭 비교 분석 | 실제 명령 수/SetPass/이벤트 줄 수 구분 |
| 21 | Atlas 개념 | 참조 텍스처 37→1, 전체 텍스처 메모리 설명 |
| 22 | MainAtlas V2, Sprites 폴더 등록, 패킹 | MainAtlas.spriteatlasv2, 112개·1페이지 |
| 23 | 회전OFF·TightOFF·Padding4·Max2048·Point·무압축 | Atlas Inspector/임포터 설정 확인 캡처 |
| 24–25 | Atlas 전후 수치, 메모리 비교 | Random50 네 조합 표, 457→2048KB |
| 26 | Sprite Atlas Analyzer 분석 | 112개·2MB·35%·미사용1.3MB 캡처 |
| 27 | Atlas 그룹 설계 예시 | README 그룹 설계 설명. 비교 실습은 MainAtlas 1개 유지 |
| 28 | 직접 측정으로 최적 설정 판단 | 마지막5000개 비교에 근거한 제한적 결론 |
| 29 | 코드·결과·README GitHub 업로드 | 이 기록과 실습 소스, CSV, 캡처를 동일 커밋으로 제출 |
| 30 | Random5000·Material Variants ON·VSync OFF, 네 조건 | 원본 로그에 머티리얼5000개, CSV 22:37–22:38 |
| 31 | 학번·이름·일시·DrawCalls/SetPass/텍스처/메모리/FPS 표 | README 최종 성능 측정표 |
| 32 | Frame Debugger 캡처2장 및 관찰표 | frame5000-on/off.jpg, 11개 SRP Batch vs5000 Draw Dynamic |
| 33 | 핵심 정리 | CPU 준비 비용, 텍스처 통합, 메모리 비용, 실측 기반 결론 |

## 구현 방식과 주의한 차이

- 반복 조건 설정과 Atlas 저장은 별도 `Week03Setup` 에디터 보조 도구를 사용했다. 제공 수업 스크립트는 수정하지 않았으며 Unity에서 실제 Play와 Frame Debugger를 실행했다.
- V2는 `.spriteatlasv2`와 `SpriteAtlasImporter` 설정을 사용한다. 최종 패킹은 무압축 RGBA8 1024×512이다.
- 5000개 SRP ON은 50개 예제와 달리 SRP Batch가11개, SetPass12로 측정됐다. 예시 값에 맞춰 결과를 바꾸지 않았다.
- FPS는 README에 명시한 표본 평균이다. 순간 Stats FPS와 측정 시점이 달라 값이 다르며, 웹 런타임 성능 결과는 아니다.
- 원본 코드는 Editor에서 폴더의 Sprite를 수집한다. 이 실습 씬을 별도 웹 플레이어로 빌드하려면 Palette를 명시적으로 저장하는 추가 작업이 필요하다. PDF의 이번 제출 범위인 Editor 분석은 모두 수행했다.
- Unity가 EditorSettings를 현재 버전 형식으로 저장하면서 기본 직렬화 항목이 추가됐다. 최종 Sprite Packer Mode는 V2, 프로젝트 기본 SRP는ON이다.
