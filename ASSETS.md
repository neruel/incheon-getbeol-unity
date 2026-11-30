# 그림·소리·글꼴

| 자산 | 출처와 제작 방식 | 게임에서 보이는 곳 |
|---|---|---|
| `Assets/Resources/Art/songdo.jpg` | 내장 OpenAI ImageGen. 송도 스카이라인과 다리, 전망 시설, 낮은 물길을 그린 새 과슈 풍경 | 타이틀·송도·탐험 완료 |
| `ganghwa.jpg`, `yeongjong.jpg` | 같은 방식으로 제작한 강화의 넓은 펄과 사행 수로, 영종·장봉의 섬과 모래갯벌 | 지역 탐험·조석 체험·기념품 |
| `map.jpg`, `reeds.png` | 내장 OpenAI ImageGen. 지역 선택용 개념도와 알파 채널이 있는 염습지 전경 | 월드맵·탐험 전경 |
| `Assets/Resources/Creatures/` | 원작자가 기존 게임에서 ImageGen으로 제작한 생물 표본 18종 | 발견·도감·탐험·기념품 |
| `Assets/Resources/Mascot/` | 제작자가 생성형 AI로 만든 '탐험가 수달' 표정·포즈 시트(`Tools/mascot/source/mascot_sheet.webp`)에서 게임에 쓰는 11개 포즈를 잘라 3배 확대·가장자리 정리. 도구 `Tools/mascot/extract.py` | 안내 말풍선·대화창·발견·도감·지도·결과 |
| `Assets/Resources/Kit/logo.png` | 제작자가 생성형 AI로 만든 일러스트 로고(`Tools/mascot/source/logo.webp`)의 흰 배경을 제거한 것. 도구 `Tools/mascot/extract.py` | 타이틀·게임 정보·로딩·기념품 |
| `Assets/Resources/Scene/` | 위 세 풍경을 원경 띠(`*_far.jpg`)와 지평선 아래가 투명한 근경(`*_near.png`)으로 나눈 패럴랙스 레이어. 생성기 `Tools/ui_kit/split_layers.py` | 2.5D 장면 |
| `Assets/Resources/Kit/` | 이 게임용으로 SVG로 직접 그린 UI 키트(패널·버튼·리본·별·월계수·지역 배지·아이콘·스위치·구름·파도 전환)과 이전 로고. AI 생성물 아님. 생성기 `Tools/ui_kit/render_ui.py` | 모든 인터페이스 |
| `Assets/Resources/Audio/bgm_*.wav`, `fanfare.wav` | 이 프로젝트용으로 새로 작곡·합성한 배경음악 4곡(타이틀·지도 / 송도 / 강화 남단 / 영종·장봉)과 결과 화면 팡파르. 샘플 없이 numpy 합성, 생성기 `Tools/make_music.py` | 화면·지역별 배경음악 |
| `Assets/Resources/Audio/` (효과음) | 음계 기반 효과음·버튼음. 생성기 `Tools/make_chimes.py` | 버튼·힌트·발견·완료 |
| `Assets/Fonts/`, `Resources/Type/` | Jua(제목, Google Fonts), Pretendard Bold(본문). 둘 다 SIL Open Font License 1.1. 게임용 TMP 문자 아틀라스와 그림자·외곽선 프리셋 | 본문·제목 |
| `Assets/TextMesh Pro/` | Unity uGUI 패키지의 TMP Essential Resources(셰이더·설정). 번들 글꼴은 용량 때문에 제외 | 글꼴 셰이더 |

원작의 교육용 그림과 합성 음원을 제작자의 지시에 따라 이전했다. 게임 그림·코드·기념품의 별도 재사용은 제작자에게 문의한다. 과학 자료는 각 제공 기관의 이용 조건을 따른다. 글꼴 고지는 [Licenses](Licenses)에 있다. [원작 에셋 기록](https://github.com/neruel/incheon-getbeol/blob/main/ASSETS.md) · [Jua](https://github.com/google/fonts/tree/main/ofl/jua) · [Pretendard](https://github.com/orioncactus/pretendard)

## 신규 풍경 생성 지시

세 배경은 같은 구도 지시에 아래 지역 묘사를 조합했다. 그림에는 텍스트·UI·발견 대상 생물을 넣지 않았다. 레퍼런스 시트는 작업 공간에서만 시각 기준으로 사용했다.

- 공통 지시 — Wide 16:9 full bleed landscape art for a premium Korean naturalist adventure videogame. Hand-painted richly textured gouache, plein-air edgework and beautiful lively color, atmospheric depth, intricate coastal geology. View looking down slightly at low tide: horizon at 27%, lower two thirds open intertidal mudflats with shallow luminous streams, small pebbles and burrow marks. No animals, people, text, graphics, frames, logos or interface.
- 송도 — Songdo, an airy distant Incheon skyline, cable bridge at right and small coastal observation shelter far left, sapphire blue skies and lush reeds at extreme corners.
- 강화 — Southern Ganghwa, broad sinuous branching silver tidal channels amid expansive rippled clay, remote small green hills, amber morning light and blue shadows.
- 영종·장봉 — Yeongjong and Jangbong islands, wooded island silhouettes, distant sea passage, sand and shell ridges with marsh grass, pearly lavender sky, golden late afternoon light.
- 지도 — Oblique overhead illustrated field atlas map of the Korean Incheon coast, north up. Ganghwa large island at upper left touching the tidal delta, Yeongjong mid-left and slender Jangbong to its northwest, mainland on right including Songdo urban coast at lower right. Warm ivory shore contour lines, teal water, fine ocean waves, green hills in gouache relief, tiny buildings. Cartographic art fills frame. No labels, no text, no characters, no markers, no UI.
- 전경 — A small isolated foreground game sprite of a natural Korean saltmarsh reed tussock, low bent fine golden and olive grass blades, small succulent red saltwort nestled against two grey wet pebbles and a little mud. Loose handpainted gouache, coastal sunlight from top left, crisp elegant edges, entirely visible, wide natural spreading shape, no sky or landscape, genuine transparent background, for the lower corner of an illustrated tidal flat game scene. No labels or letters.
