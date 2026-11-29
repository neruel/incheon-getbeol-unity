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

## 개선 기록

### 2026-11-30 · 게임 손맛, 안내, 등급, 공유
- 빈 갯벌을 누르면 물결 링과 효과음이 나고, 3번 연속 빗나가면 단서 트레이가 살짝 흔들립니다.
- 1.6배 이상 확대하면 숨은 생물이 가끔 꿈틀거려 "자세히 보면 보이는" 경험을 줍니다.
- 발견 순간 카메라가 생물로 다가가고, 생물이 튕기며 반짝인 뒤 발견 카드가 열립니다.
- 45초 동안 진전이 없으면 안내 게가 생물 행동에 맞는 관찰 팁을 말풍선으로 알려 줍니다(누르면 닫힘).
- 합성 환경음(파도·물새, 24초 반복)과 빗나감·책장·생물 종류별 발견음(새·게·조개·물튀김·풀)을 추가했습니다 — `Tools/make_ambience.py`.
- 키보드: 방향키/WASD 이동, +/- 확대, H 힌트, F 전체 보기, Esc 창 닫기(발견 카드에서는 '계속 탐험'과 같은 동작).
- 탐험가 등급(새내기 탐험가 → 갯벌 관찰가 → 갯벌 탐험가 → 갯벌 연구원 → 갯벌 박사, 도감 수 + 지역별 최고 별 합계 0–27점)을 타이틀·도감·결과 화면에 표시하고, 등급이 오르면 결과 화면에서 축하합니다.
- 링크 공유용 미리보기 이미지(Open Graph, `og.jpg`)를 넣었습니다.
- 수정: 새로 추가한 한글이 글꼴 아틀라스에 없어 빈칸으로 보이던 문제 — 이제 웹 빌드 때마다 아틀라스를 다시 만듭니다.
- 배포 스크립트: `bash Tools/deploy_pages.sh` (Build/Web → gh-pages).
- 검증: EditMode 7/7, 브라우저 QA 콘솔 오류 0, 도감 18종 넘침 검사 통과.

### 2026-11-30 · 재탐험 변화와 색감 조화
- 18종 모두에 서식지에 맞는 대체 숨는 위치(`ax`, `ay`)를 추가했습니다. 이미 기록이 있는 지역을 다시 탐험하면 생물마다 50% 확률로 대체 위치에 나타납니다. 대체 위치 18곳은 화면 캡처로 하나씩 확인했습니다.
- 생물 그림에 지역별 빛 색(송도 맑은 낮, 강화 노을빛, 영종 저녁 보랏빛)을 아주 약하게 입혀 배경과 어울리게 했습니다.
- 배치 도구(Getbeol ▸ Species placement)에서 대체 위치도 편집할 수 있습니다. 테스트가 대체 위치도 트레이·화면 가장자리를 피하는지 검사합니다.

## 실행

- Unity 6000.6.11f1로 열고 `Assets/Scenes/Game.unity` 재생.
- 배치 빌드: `CoastBuild.Prepare` → `CoastBuild.Web` (README 참고).
- 재배포: `CoastBuild.Web` 후 `bash Tools/deploy_pages.sh`.

## 다음 작업

- 실제 모바일 기기 테스트(iOS Safari / Android Chrome).
- 마스코트: 원작 안내 게 그림을 재사용 중. 디자인 가이드의 탐험가 캐릭터 그림(투명 PNG)으로 `Assets/Resources/Art/mascot.png`를 교체하면 반영됩니다.
- 후보: 상황별 마스코트 표정(그림 필요), 생물 그림과 배경의 색감 조화, 지역별 과학 미니 콘텐츠.

## 작업 재개 절차

1. `git pull` 후 Unity 6000.6.11f1로 프로젝트 열기(Library는 자동 생성).
2. 문제가 있으면 메뉴 Getbeol ▸ 2. Prepare project 실행.
3. `python -m http.server 8766 --directory Build/Web` + `python Tests/web_qa.py http://127.0.0.1:8766/`로 회귀 확인.
