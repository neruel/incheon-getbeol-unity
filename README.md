# 인천 갯벌 탐험 2.1 — Incheon Getbeol Explorer

> 인천의 자연에서 과학을 발견하다.

### ▶ [지금 플레이하기 — nerueldev.github.io/incheon-getbeol-unity](https://nerueldev.github.io/incheon-getbeol-unity/)

브라우저에서 바로 실행됩니다(설치·로그인 없음, 약 16 MB). 데스크톱·태블릿과 휴대폰 **세로·가로 화면을 모두 네이티브 지원**하며, 플레이 도중 화면을 돌려도 탐험 기록과 타이머가 그대로 유지됩니다.

[![인천 갯벌 탐험 2.0 타이틀 화면](docs/screenshots/01-title.png)](https://nerueldev.github.io/incheon-getbeol-unity/)

인천의 세 갯벌(송도 · 강화 남단 · 영종·장봉)을 탐험가 수달과 함께 누비며, 관찰 단서로 생물 18종을 찾아 도감을 채우는 **Unity 2.5D 생태 탐험 웹게임**입니다. 전국 갯벌의 약 29%가 모인 인천 갯벌의 생물다양성과 과학적 가치를 어린이와 시민이 직접 관찰하며 배울 수 있도록 만들었습니다. HTML로 만든 프로토타입 1.0의 규칙·생물 데이터를 이어받아 화면·연출·콘텐츠를 Unity로 새로 만든 완성판입니다.

**기획·개발 [@nerueldev](https://github.com/nerueldev)** · 2026 인천과학상점 공모전 출품작 · 공식 홍보 영상: [YouTube](https://youtu.be/F3VBV0OvAGc)

| 타이틀 | 탐험 지도 |
|---|---|
| ![](docs/screenshots/01-title.png) | ![](docs/screenshots/02-map.png) |
| **갯벌 탐험 (HUD)** | **생물 발견** |
| ![](docs/screenshots/03-field.png) | ![](docs/screenshots/04-discovery.png) |
| **생태 도감** | **탐험 완료** |
| ![](docs/screenshots/05-journal.png) | ![](docs/screenshots/06-result.png) |
| **탐험가 수달의 엽서함** | **탐사 엽서 (디지털 굿즈)** |
| ![](docs/screenshots/12-postcards.png) | ![](docs/screenshots/goods-postcard.png) |

스크린샷은 모두 실제 Unity Web 빌드를 브라우저에서 실행해 캡처한 화면입니다(`Tests/web_qa.py`).

## 게임 흐름

탐험 지역 선택 → 탐험 브리핑 → 관찰 단서 읽기 → 갯벌 관찰(드래그·확대) → 생물 발견 → 과학 정보 → 도감 등록 → 탐험 완료(별점·배지·탐사 엽서) → 다음 지역

- **3개 지역 × 6종 = 18종**, 지역별 5분 탐험. 시간이 끝나도 실패하지 않고 **자유 탐험**으로 이어집니다.
- **별점**: 시간 내 + 위치 힌트 1회 이하 ★3, 힌트 2회 이상 ★2, 시간 초과 ★1. 지역별 최고 기록 저장.
- **위치 힌트 3회**, 처음 발견과 **다시 만난 생물**을 구분(이미 도감에 있는 생물을 다시 등록하지 않음).
- 생물마다 굴 숨기·옆걸음·뛰기·흔들림 등 **행동 단서**가 있습니다.

## 스테이지

| | 지역 | 주제 | 배경음악 |
|---|---|---|---|
| 01 | 송도 | 도시와 자연의 공존 — 도시 스카이라인 앞 갯벌, 저어새·검은머리갈매기 | 시티 신스팝 |
| 02 | 강화 남단 | 조석과 갯벌의 과학 — 넓은 펄과 갯골, 농게·말뚝망둥어·칠면초 | 펑크 그루브 |
| 03 | 영종·장봉 | 섬과 철새의 생명길 — 섬 갯벌, 흰발농게·검은머리물떼새 | 탁 트인 질주 |

## 주요 기능

- **탐험가 수달**: 상황마다 20가지 포즈로 반응하는 마스코트 — 인사·길 안내·발견 축하, 힌트를 다 쓰면 머쓱, 등급이 오르면 점프, 지도를 그대로 두면 낮잠
- 레이어형 **2.5D 장면**: 원경 하늘 띠 / 흐르는 구름 / 철새 / 수면 반짝임이 있는 갯벌 / 생물 / 전경 갈대. 생물은 갯벌 레이어와 같은 좌표에 있어 **보이는 위치와 클릭 판정이 일치**합니다.
- 마우스 드래그·휠 확대, 터치 드래그·**핀치 줌**·**더블탭 확대**, 확대/축소/전체 보기 버튼
- **생태 도감**(탐험 수첩): 지역 책갈피 + **생물 분류 필터**(갑각류·연체동물·조류·어류·기타), 표본 액자, 관찰 포인트·사는 곳·먹이·보전 정보·출처, 종 자료 링크
- **발견 카드**: 관찰 포인트·생태 이야기·서식지·**먹이** 정보와 도감 등록 현황을 한눈에 확인
- **밀물과 썰물 실험**(교육용 개념 체험), **과학 노트**(도시 갯벌 · 갯벌의 형성 · 철새 이동 경로)
- **현장 방문 안내**: 시설 안내·지도·물때 링크, 갯벌 안전·생물 보호 수칙
- **디지털 굿즈**(PNG 저장): 지역 탐험을 마치면 도착하는 **탐험가 수달의 탐사 엽서**(지역별 일러스트 3종, 지도의 엽서함에서 다시 보기), 생물 카드, 지역 탐험 배지, 18종 완성 시 휴대폰 배경화면·도감 완성 인증서
- **수달 가이드**: 45초 동안 진전이 없으면 생물의 행동을 단서로 한 관찰 팁
- **재탐험 변화**: 다시 탐험하면 일부 생물이 다른 서식 위치에 숨어 있음
- **탐험가 등급**: 도감 수집과 별점으로 새내기 탐험가 → 갯벌 박사까지
- **소리**: 지역마다 다른 배경음악과 탐험 완료 팡파르, 생물 종류별 소리, 파도·물새 환경음
- 키보드(방향키·+/-·H·F·Esc), **4종 화면 비율 대응**(휴대폰 세로·휴대폰 가로·태블릿·데스크톱, 작은 글씨 확대, 넓은 터치 영역, 아이폰 사파리 주소창 변화에도 선명한 화면)
- 설정: 배경 음악, 효과음, **움직임 줄이기**, 기록 초기화 / 게임 정보(출처·AI 활용·공식 영상·개발자 정보)
- 로컬 저장(PlayerPrefs, 웹에서는 브라우저 IndexedDB), 저장 데이터 버전 관리

## 기술 스택

- **Unity 6000.6.11f1** (Unity 6), C#, Built-in 2D 렌더링(감마), uGUI + TextMesh Pro
- 패키지: `com.unity.ugui`, `com.unity.2d.sprite`, `com.unity.test-framework` (유료·무거운 패키지 없음)
- 플랫폼: **Unity Web** (gzip + Decompression Fallback → 일반 정적 호스팅에서 동작)
- UI 키트·아이콘: SVG로 그린 뒤 렌더링한 PNG (`Tools/ui_kit/render_ui.py`), 배경음악·효과음: numpy 합성 (`Tools/make_music.py`, `Tools/make_chimes.py`)

```
Assets/
  Scripts/Core      GameRoot(부팅·화면 전환·모달·오디오), QAHooks(개발자 전용 테스트 브리지)
  Scripts/Data      카탈로그/저장 데이터 구조 (ExpeditionData)
  Scripts/Gameplay  FieldRun — 탐험 규칙(타이머·힌트·별점·발견 판정), UI와 분리
  Scripts/Screens   Title, Map(+브리핑), Field, DiscoveryCard, Journal, Result, Tide, Dialogs
  Scripts/UI        Theme(팔레트·폰트), UIKit(패널·버튼·리본·칩 빌더), Tween
  Scripts/Effects   CoastScene(2.5D 레이어), CoastalFlock, TideWater
  Scripts/Platform  Platform(링크·다운로드), Souvenir(굿즈 렌더링)
  Editor/           CoastBuild(폰트·씬·빌드 자동화), CoastImport(텍스처 규칙), SpotEditor(생물 배치 도구)
  Resources/        Art, Scene(레이어), Creatures, Mascot, Kit(UI), Audio, Data/catalog.json, Type(TMP 폰트)
  WebGLTemplates/   웹 페이지(로딩 화면, 화면 맞춤), youtube.html(공식 영상 연결)
  Tests/EditMode    규칙·데이터·저장 테스트
Tests/web_qa.py     실제 웹 빌드 브라우저 QA + 스크린샷
```

## 실행과 빌드

에디터에서: Unity Hub로 폴더를 열고 `Assets/Scenes/Game.unity`를 재생합니다. 메뉴 **Getbeol** 에서 준비·빌드·생물 배치 도구를 쓸 수 있습니다.

명령줄(배치 모드):

```bash
Unity -batchmode -nographics -quit -projectPath . -executeMethod CoastBuild.Prepare -logFile -
```

```bash
Unity -batchmode -nographics -quit -projectPath . -executeMethod CoastBuild.Web -logFile -
```

```bash
Unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml
```

배포: `main`은 Unity 소스, `gh-pages`는 웹 빌드 전용입니다(`bash Tools/deploy_pages.sh`). GitHub Pages는 `.unityweb` 파일에 `Content-Encoding` 헤더를 붙이지 않으므로 **gzip + Decompression Fallback** 설정을 유지해야 합니다. 공식 영상 링크는 배포된 `youtube.html`의 `VIDEO` 한 줄만 바꾸면 되고, 다시 빌드할 필요가 없습니다.

웹 빌드 확인(아무 정적 서버나 가능):

```bash
python -m http.server 8766 --directory Build/Web
```

```bash
python Tests/web_qa.py http://127.0.0.1:8766/
```

## 검증 상태 (2026-12-04)

| 항목 | 결과 |
|---|---|
| C# 컴파일 | 오류 0 |
| EditMode 테스트 | 11 / 11 통과 (18종·3지역 데이터, 대체 위치·출처/링크 검사, 도감 분류 필터 4군, 세로/가로 기준 해상도, 별점·시간 초과 규칙, 신규/재발견, 기록, 탐험가 등급, 저장 직렬화) |
| Unity Web 빌드 | 성공, 약 16 MB (data 10.3 MB + wasm 6.1 MB, gzip + Decompression Fallback) |
| GitHub Pages 배포 | 공개 URL에서 로딩·화면 전환·실제 클릭 발견·굿즈 다운로드 확인, 콘솔 오류 0 |
| 브라우저 실행(Edge) | 전 화면 이동·실제 포인터 클릭 발견·조석 버튼·굿즈 7종 다운로드·지역별 배경음악 전환 확인, 콘솔 오류 0 |
| 멀티 비율·모바일 에뮬레이션 | `Tests/mobile_qa.py` — 휴대폰 세로(`390×844`)·가로(`844×390`)·태블릿 세로(`768×1024`)·가로(`1024×768`) 전 화면, 더블탭 확대·핀치 줌·터치 발견·도감 분류 필터·세로 넘침 0·탐험 중 실시간 회전 상태 보존 확인, 콘솔 오류 0 |

## 알려진 한계

- 실제 휴대폰 기기(iOS Safari·Android Chrome)에서의 터치·성능은 에뮬레이션으로 확인했습니다(세로·가로 모두 지원).
- 배경·지도·생물 그림은 생성형 AI로 만든 **교육용 재현 그림**이며 실제 지형·건물·출현 시기와 다를 수 있습니다. 조석 화면은 **개념 체험**이며 실제 물때 예측이 아닙니다.
- 외부 링크는 브라우저 팝업 정책에 따라 한 번 더 눌러야 열릴 수 있습니다.

## 출처 · AI 활용 · 라이선스

- 생물·과학 자료와 검토 내역: [SCIENCE.md](SCIENCE.md) (MBRIS, 국립생태원, WoRMS, 인천시 자료 등)
- 그림·소리·글꼴 출처: [ASSETS.md](ASSETS.md), 글꼴 라이선스: [Licenses](Licenses) (Jua, Pretendard — SIL OFL 1.1)
- 생성형 AI 활용: 배경·지도·생물·마스코트·로고 그림 생성(생성형 AI 이미지 도구), 코드 작성·검수 보조(AI 코딩 도구). 기획, 자료 조사, 과학 내용 검토, 디자인 방향 결정과 최종 검수는 제작자가 직접 했습니다.
- 별도의 오픈소스 라이선스를 부여하지 않으므로 게임 그림·코드의 모든 권리는 제작자에게 있습니다. 복제·수정·재배포 등 이용은 먼저 제작자에게 문의해 주세요([GitHub @nerueldev](https://github.com/nerueldev)). 과학 자료는 각 제공 기관의 이용 조건을 따릅니다.
