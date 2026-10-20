# 컴포넌트 Inspector 확인 — 2026-10-20

PDF 18–21쪽 순서의 Player, Enemy, Projectile, Main Camera, Canvas를 Unity 편집기에서 실제 선택해 Inspector를 확인했다. 아래 캡처는 실제 편집기 화면이다.

| 대상 | 확인 결과 | 캡처 |
|---|---|---|
| Player | Scale 1, Order 2, Gravity 0, CircleCollider 반지름 0.45, 이동/피격/체력/무기 스크립트 | [상단](screenshots/player-inspector.jpg), [스크립트](screenshots/player-scripts.jpg) |
| Enemy.prefab | 빨간 원, Order 1, Gravity 0, 반지름 0.4, EnemyAI/HitReceiver/Health | [렌더링·물리](screenshots/enemy-inspector.jpg), [AI·체력](screenshots/enemy-scripts.jpg) |
| Projectile.prefab | 노란 원, Order 3, Gravity 0, 반지름 0.12, Is Trigger, Projectile | [렌더링](screenshots/projectile-inspector.jpg), [충돌·스크립트](screenshots/projectile-script.jpg) |
| Main Camera | Orthographic, Size 7, Solid Color 남색 배경, CameraFollow 대상 Player | [카메라](screenshots/camera-final.jpg) |
| Canvas | Screen Space Overlay, Scale With Screen Size, Graphic Raycaster, HUD 참조 | [Canvas](screenshots/canvas-hierarchy.jpg) |
| HpBar / ExpBar | Slider, Fill Rect 참조 및 0–1 범위 | [HP](screenshots/hp-inspector.jpg), [EXP](screenshots/exp-inspector.jpg) |
| ScoreText | TextMeshPro - Text (UI), LiberationSans SDF | [TMP](screenshots/score-inspector.jpg) |
| GameOverPanel | ResultText / RestartBtn 자식 구조 | [펼친 Hierarchy](screenshots/sprite-import.jpg) |

저장된 카메라에는 대상이 None인 CameraFollow와 Player가 지정된 CameraFollow가 함께 있다. 원본 코드의 `target == null` 검사로 전자는 아무 동작도 하지 않으며 후자가 추적한다. 이번 실습은 기존 씬과 수업 게임 소스를 변경하지 않았다.

Player 스프라이트는 64×64px, 기본 PPU 64다. PDF의 128px 도식은 개념 설명 예시다. Editor 설정은 Force Text (2), Visible Meta Files를 사용한다.
