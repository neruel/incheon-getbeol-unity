# 개발 기록 (PROGRESS)

## 현재 상태 — 2026-11-30

Unity 리메이크 1차 완성. 저장소 공개, GitHub Pages 배포 완료.

- 소스: https://github.com/neruel/incheon-getbeol-unity (main)
- 게임: https://neruel.github.io/incheon-getbeol-unity/ (gh-pages)
- 원작(HTML): https://github.com/neruel/incheon-getbeol

## 리메이크에서 한 일

1. **프로젝트 기반 정리** — Unity 6000.6.11f1 기준으로 `Packages/`, `ProjectSettings/`를 정리해 clone만으로 열 수 있게 했습니다. 패키지는 최소 구성(ugui, 2d.sprite, test-framework)과 TMP Essential Resources만 사용합니다.
2. **코드 구조 재설계** — 절대좌표 기반 단일 클래스를 화면별 클래스(Title/Map/Field/DiscoveryCard/Journal/Result/Tide/Dialogs), 탐험 규칙(FieldRun — UI와 분리해 테스트 가능), UI 키트(UIKit/Theme/Tween), 2.5D 장면(CoastScene)으로 나눴습니다. 앵커 기반 레이아웃 + CanvasScaler(Expand) + Safe Area로 화면 비율에 대응합니다.
3. **UI 아트** — 디자인 가이드에 맞춘 벡터 UI 키트 71종(패널·알약 버튼·리본·별·월계수·지역 배지·아이콘·스위치)과 나무 간판 로고. `Tools/ui_kit/render_ui.py`로 다시 만들 수 있습니다.
4. **2.5D 연출** — 배경을 원경 띠/근경 갯벌로 분리(`Tools/ui_kit/split_layers.py`)하고 구름·철새·수면·갈대 연출과 제한 패럴랙스를 넣었습니다.
5. **화면** — 6개 주요 화면과 조석 실험·설정·정보·방문 안내·굿즈 화면을 새로 디자인했습니다.
6. **검증·최적화** — EditMode 테스트 6/6 통과. 웹 빌드를 31 MB → 13 MB로 줄였습니다(텍스처 해상도를 4의 배수로 맞춰 압축 적용, 폰트 아틀라스 축소). 브라우저 QA(`Tests/web_qa.py`)에서 콘솔 오류 0, 실제 클릭 발견, 새로고침 후 저장 복원, 3가지 화면 비율을 확인했습니다.
7. **공개 전 점검** — 전체 커밋 이력에서 개인정보·인증 정보가 없는지 확인했습니다.

## 실행

- Unity 6000.6.11f1로 열고 `Assets/Scenes/Game.unity` 재생.
- 배치 빌드: `CoastBuild.Prepare` → `CoastBuild.Web` (README 참고).
- 재배포: `CoastBuild.Web` → `Build/Web` 내용과 `.nojekyll`을 gh-pages 브랜치에 커밋·push.

## 다음 작업

- 실제 모바일 기기 테스트(iOS Safari / Android Chrome).
- 마스코트: 원작 안내 게 그림을 재사용 중. 디자인 가이드의 탐험가 캐릭터 그림(투명 PNG)으로 `Assets/Resources/Art/mascot.png`를 교체하면 반영됩니다.
- 후보: 상황별 마스코트 표정, 탐험가 등급, 효과음 다양화.

## 작업 재개 절차

1. `git pull` 후 Unity 6000.6.11f1로 프로젝트 열기(Library는 자동 생성).
2. 문제가 있으면 메뉴 Getbeol ▸ 2. Prepare project 실행.
3. `python -m http.server 8766 --directory Build/Web` + `python Tests/web_qa.py http://127.0.0.1:8766/`로 회귀 확인.
