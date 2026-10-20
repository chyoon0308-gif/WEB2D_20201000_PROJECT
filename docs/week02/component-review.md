# 저장된 컴포넌트 검토 — 2026-10-20

Inspector에 표시되는 값의 원천인 씬·프리팹 파일과 제공 빌더를 대조했다. 이 기록은 Inspector 화면을 직접 조작한 증거는 아니다.

| 대상 | 확인 값 | 의미 |
|---|---|---|
| Player | Sprite Order 2, CircleCollider2D 반지름 0.45, Scale 1 | 적보다 앞에 표시하고 원형 충돌 사용 |
| Enemy.prefab | Order 1, Gravity Scale 0, Constraints 4, 반지름 0.4, Is Trigger 0 | 중력 없이 이동하며 Z 회전 고정 |
| Projectile.prefab | Order 3, Gravity Scale 0, Constraints 4, 반지름 0.12, Is Trigger 1 | 가장 앞에 표시하며 트리거로 피격 처리 |
| Main Camera | Orthographic 1, Size 7, CameraFollow | 원근 없이 세로 14 unit 표시, 플레이어 추적 |
| Canvas | Screen Space Overlay, HP/EXP Slider, TMP, HUD | 월드 오브젝트 위에 상태 표시 |
| Player sprite | 64×64px, PPU 64 | 기본 표시 폭 1 unit |
| Editor | Force Text (2), Visible Meta Files | 씬·에셋 변경을 Git으로 추적 |

기존 제공 게임 스크립트에는 이번 검증으로 인한 변경이 없다.
