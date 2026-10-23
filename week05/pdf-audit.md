# PDF 35쪽 최종 대조

기준: 「5주차 카메라·UI 구성과 에셋(수정됨)」. 2026-10-21 정리.
실측 결과·환경 차이·측정 한계는 README에 기록했다. 표의 예시 수치를 맞추는 과제가 아니므로 실제 값으로 제출한다.

| PDF | 내용 | 수행 및 근거 |
|---|---|---|
| 1~3 | 제목·목차·카메라/UI/에셋 최적화 관점 | README 요약·분석 |
| 4 | 4주차 게임 맵 위 패키지 임포트 | CG2Week5 소스와 메뉴, SampleScene |
| 5~6 | Cinemachine 리그·Follow·Confiner·기존Follow 해제 | checkpoint.txt, 최종씬; Shake/Zoom OFF |
| 7 | 우상단 Confiner ON/OFF | camera-verification.txt, confiner-corner-on/off.jpg |
| 8~11 | 직교Size·px/텍셀·5단계 실제 측정 | size-measurements.txt, README 계산표; 최종Size7 |
| 12 | 기존HUD 해상도3종 | old-1080/720/free.jpg |
| 13 | 3 Canvas·Scaler·앵커·Raycast | checkpoint.txt, ui-run.jpg |
| 14 | 레벨업3카드·상점·일시정지·연속레벨 | ui-verification.txt, level-real/tab-blocked·shop/purchased·queue-first/second.jpg |
| 15~16 | Canvas 분리/합침·Frame Debugger·CPU/GPU 해석 | fd-split/merged.jpg, README UI표·분석 |
| 17 | Overlay/Camera/World 렌더 위치 | fd-camera/world.jpg, 최종Overlay 복구 |
| 18 | UI Sorting Layer | ProjectSettings/TagManager.asset의 UI, Camera 모드 검증 |
| 19~21 | AI 원본5장·배경·워터마크·바닥 정리 | generated-sources.png; 패키지에서 이미 정리된 Raw 사용. 미정리 원본을 정리했다고 주장하지 않음 |
| 22 | AI패키지11종 가공·교체·저장 | CG2Week5AI, MyArt, custom-art-processing.txt. 이후 직접생성2종 최종적용 |
| 23 | 기존/AI 각2회, 0~11초, 0.5초 간격 | editor-samples.csv, editor-summary.json; Verts 포함 |
| 24 | 배칭·Tight 메시 분석 | README 실제평균 및 변동 한계 |
| 25~26 | 메모리/파일/빌드크기 참고자료·숨은참조 | 이 두 쪽은 실제 크기 비교 제외 명시. README 원리 설명, 숨은아이콘7개 정리 |
| 27 | Web 실행·시크릿·같은창·장치변경 | 두 빌드성공, browser-results.json, responsive-1280/mobile-clean.jpg |
| 28 | Network/Rendering/Performance/작업관리자 | browser-*-network.txt, rendering/performance/memory 캡처와 원문. GPU —는 미제공값으로 기록 |
| 29 | 10초rAF·초기3초제외·3회중앙값 | browser-probe.js, browser-results/summary.json, console-proof 캡처. 긴 입력 대신 같은계산함수 사전삽입 후 w5() 실행 |
| 30~32 | 기존/AI·에디터/웹 비교·종합분석 | README 브라우저표 및 제한사항 |
| 33~34 | README 요약·실측표·분석·직접생성 Player/Enemy·이미지2장 | 최상위 README, asset-prompts.md, generated-sources.png와 ai-applied.jpg |
| 35 | 핵심정리 | README 해석 |

## 환경에 따른 차이

- Unity6.6의 실제 Frame Debugger 이벤트명·개수와 Mac Retina 렌더 해상도를 그대로 기록했다.
- Web Development 무압축 실행은 PDF27쪽 개발 빌드 방식이다. Brotli 예시12MB와 비교하지 않는다.
- Performance는10초 대기 후 정지했지만 조작시간까지 trace에 포함돼11.24/11.55초다. 별도 참고 구간이며 정확한10초 전투비교는 rAF6회 기록이다.
- 작업관리자 메모리는 별도 시점·캐시페이지 포함값이다. GPU열의 —는0이 아니다. 에셋별GPU메모리 절감량으로 해석하지 않는다.
- 모바일은 Chrome장치에뮬레이션에서 표시를 검증했으며 실제기기 성능이나터치입력을 검증한 것은 아니다.
