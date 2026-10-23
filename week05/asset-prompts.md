# 직접 생성 에셋 — PDF 34쪽 과제

기준: 제공 `5주차_asset_prompt.md`의 공통 스타일·색 구분·크기 규격을 유지하고 Player와 Enemy의 캐릭터 요구사항을 수정했다.
생성: OpenAI 이미지 생성 도구, 2026-10-20 (한국 시간). 도구가 개별 모델 버전을 반환하지 않아 모델명은 기록하지 않음.
원본은 `Assets/CG2Week5/MyArt/_Raw/player_robot.png`, `enemy_drone.png`.

## 공통 요구사항

```text
Game sprite for a top-down 2D survival game. Flat cartoon style with bold shapes,
a thick dark outline (#14121A), 3-5 solid colors, no gradients, no texture, no fine details.
Solid flat #FF00FF magenta background filling the entire image, no shadow, no floor,
no glow, no text, no watermark, no border. Do not use magenta, purple or pink anywhere on the subject.
Square 1:1 image. Use big simple shapes that remain readable at 64 or 48 pixels.
```

## Player 변경 요구사항

```text
A small chibi exploration robot hero, full body, front view, centered,
filling about 70% of the image height with even margins.
Bright white armor, light cyan (#6EC6FF) visor and chest, orange (#FF9A3C) antenna.
Big head, short chunky legs, a compact blaster kept close to the body.
Bright silhouette readable on dark navy (#2A2E39) floor. Final game sprite 64x64 pixels.
```

## Enemy 변경 요구사항

```text
A round green enemy drone, front view, centered, filling about 65% of the image.
Bright green (#57C757) shell, simple angular black eyes, a lighter green face panel,
small side fins. No legs, no blurred rotor, no shadow.
Simple round silhouette readable at 48x48 pixels.
```

위 내용은 제출용으로 정리한 생성 요구사항이다. 결과에는 일부 음영이 있어 완벽한 단색 스타일이라고 주장하지 않는다. 원본 마젠타 배경 제거·알파 정리·64/48px 축소·PPU64 적용 후 가독성을 별도로 검수한다.
