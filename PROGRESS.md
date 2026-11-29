# 개발 기록 (PROGRESS)

## 현재 단계 — 2026-11-30

PHASE 0–6 완료. 저장소 공개 전환, GitHub Pages 배포 완료.

- 소스: https://github.com/neruel/incheon-getbeol-unity (main)
- 게임: https://neruel.github.io/incheon-getbeol-unity/ (gh-pages)
- 공개 전 전체 이력 점검: 개인정보·인증 정보·지원서·원본 기획서 없음. 커밋 작성자 이메일 1건을 noreply 주소로 교체(파일 내용 변경 없음).
- 재배포: `CoastBuild.Web` → `Build/Web` 내용과 `.nojekyll`을 gh-pages 브랜치에 커밋·push.

## 이번 세션에서 한 일 (Claude Code)

1. **프로젝트 기반 복구** — 이전 세션이 남긴 저장소에는 `Packages/`, `ProjectSettings/`가 비어 있고 커밋되지 않아 clone만으로는 열 수 없었다. 설치된 Unity 6000.6.11f1 기준으로 다시 만들고 최소 패키지(ugui, 2d.sprite, test-framework)로 정리, TMP Essential Resources 포함.
2. **코드 재구성** — 절대좌표 단일 클래스(Explorer)를 화면별 클래스(Title/Map/Field/DiscoveryCard/Journal/Result/Tide/Dialogs), 탐험 규칙(FieldRun, UI 분리·테스트 가능), UI 키트(UIKit/Theme/Tween), 2.5D 장면(CoastScene)으로 분리. 앵커 기반 레이아웃 + CanvasScaler(Expand) + Safe Area.
3. **새 UI 아트** — 디자인 가이드 기준 벡터 UI 키트 71종(패널·알약 버튼·리본·별·월계수·지역 배지·아이콘·스위치), 나무 간판 로고. `Tools/ui_kit/render_ui.py`로 재생성 가능.
4. **2.5D** — 배경을 원경 띠/근경 갯벌로 분리(`Tools/ui_kit/split_layers.py`), 구름·철새·수면·갈대 연출, 제한 패럴랙스.
5. **화면 6종 + 조석 실험·설정·정보·방문 안내·굿즈** 재디자인.
6. **검증** — EditMode 테스트 6/6, 웹 빌드 13 MB(31 MB → 13 MB: 텍스처 해상도를 4의 배수로 맞춰 압축 적용, 폰트 아틀라스 축소), 브라우저 QA(`Tests/web_qa.py`) 콘솔 오류 0, 실제 클릭 발견, 새로고침 후 저장 복원, 3가지 화면 비율.

## 실행 가능한 상태

- Unity 6000.6.11f1로 열고 `Assets/Scenes/Game.unity` 재생 → 바로 플레이 가능.
- `CoastBuild.Prepare` → `CoastBuild.Web` 순으로 배치 빌드 가능(README 참고).

## 남은 문제 / 다음 작업

- 실제 모바일 기기 테스트(iOS Safari / Android Chrome) 미실시.
- 마스코트: 원작 안내 게 재사용. 디자인 가이드의 탐험가 캐릭터 그림(투명 PNG)을 받으면 `Assets/Resources/Art/mascot.png` 교체로 반영 가능.
- P1 후보: 상황별 마스코트 표정, 탐험가 등급, 효과음 다양화.

## 재개 절차

1. `git pull` 후 Unity 6000.6.11f1로 프로젝트 열기(Library는 자동 생성).
2. 문제가 있으면 메뉴 Getbeol ▸ 2. Prepare project 실행.
3. `python -m http.server 8766 --directory Build/Web` + `python Tests/web_qa.py http://127.0.0.1:8766/`로 회귀 확인.
