<table>
  <tr>
    <th colspan="3">2주차 문제 풀기</th>
  </tr>
  <tr>
    <th width=33%>Normal</th>
    <th width=33%>PPU 32</th>
    <th width=33%>Scale 2</th>
  </tr>
  <tr>
    <td><img src="screenshots/스크린샷 2026-12-15 113407.png" width="400"></td>
    <td><img src="screenshots/스크린샷 2026-12-15 113926.png" width="400"></td>
    <td><img src="screenshots/스크린샷 2026-12-15 113642.png" width="400"></td>
  </tr>
  <tr>
    <td>일반 상태</td>
    <td>적 스프라이트, 플레이어 스프라이트 PPU를 32로 조정했는데, 그 결과 적과 플레이어는 커졌지만 스프라이트를 조정하지 않은 projectile 스프라이트는 PPU 조정의 영향을 받지 않았다. 그러므로 스프라이트의 PPU를 조정하면 해당 스프라이트를 사용하는 경우에만 영향을 받음을 알 수 있었다.</td>
    <td>Player와 EnemySpawner의 Scale을 2로 조정해보니 이번에는 적과 플레이어와 함께 플레이어에 포함돼 있는 projectile도 함께 커졌다. PPU를 조정하는 방법과 다르게 Scale을 조정하면 적용 범위도 달라지는 것으로 보인다.</td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="3" width=1200px>3주차 SRP Batcher</th>
  </tr>
  <tr>
    <th width=50%>조건</th>
    <th width=25%>Draw Calls</th>
    <th width=25%>SetPass Calls</th>
  </tr>
  <tr>
    <td>SRP Batcher ON (기본값)</td>
    <td>5에서 시작, 오브젝트 추가에 따라 변동</td>
    <td>6</td>
  </tr>
    <tr>
    <td>SRP Batcher OFF</td>
    <td>6 / 7(총 발사 시)</td>
    <td>7 / 8(총 발사 시)</td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="4" width=1200px>Draw call (SRP Batcher 비활성화)
</th>
  </tr>
  <tr>
    <th width=20%>mode</th>
    <th width=20%>텍스처</th>
    <th width=30%>Draw Calls</th>
    <th width=30%>SetPass</th>
  </tr>
  <tr>
    <td>single</td>
    <td>1</td>
    <td>2</td>
    <td>2</td>
  </tr>
  <tr>
    <td>random</td>
    <td>37</td>
    <td>38 (37 instances)</td>
    <td>38</td>
  </tr>
</table>
<table>
  <tr>
    <th colspan="4" width=1200px>Draw call (SRP Batcher 활성화)
</th>
  </tr>
  <tr>
    <th width=20%>mode</th>
    <th width=20%>텍스처</th>
    <th width=30%>Draw Calls</th>
    <th width=30%>SetPass</th>
  </tr>
  <tr>
    <td>single</td>
    <td>1</td>
    <td>51 (50 instances)</td>
    <td>2</td>
  </tr>
  <tr>
    <td>random</td>
    <td>37</td>
    <td>51 (50 instances)</td>
    <td>2</td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="4" width=1200px>3주차 Sprite Atlas</th>
</th>
  </tr>
  <tr>
    <th width=25%>항목</th>
    <th width=25%>Atlas 전</th>
    <th width=25%>Atlas 후</th>
    <th width=25%>변화</th>
  </tr>
  <tr>
    <td>Draw Calls</td>
    <td>38</td>
    <td>2</td>
    <td>큰 폭으로 감소</td>
  </tr>
  <tr>
    <td>SetPass Calls</td>
    <td>38</td>
    <td>2</td>
    <td>큰 폭으로 감소</td>
  </tr>
  <tr>
    <td>참조 텍스처 수</td>
    <td>37</td>
    <td>1</td>
    <td>참조 텍스처가 통합됨</td>
  </tr>
  <tr>
    <td>텍스처 메모리</td>
    <td>457KB</td>
    <td>2048KB</td>
    <td>메모리 증가</td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="6" width="1200">성능 측정 기록표</th>
  </tr>
  <tr>
    <td colspan="2">학번 : 20230972</td>
    <td colspan="2">이름 : 김명수</td>
    <td colspan="2">측정 일시 : 2026. 12. 15.</td>
  </tr>
  <tr>
    <th width="25%">조건</th>
    <th width="15%">Draw Calls</th>
    <th width="15%">SetPass</th>
    <th width="15%">텍스처 수</th>
    <th width="20%">텍스처 메모리</th>
    <th width="10%">FPS</th>
  </tr>
  <tr>
    <td>SRP ON · Atlas X</td>
    <td>5001</td>
    <td>12</td>
    <td>112</td>
    <td>1432KB</td>
    <td>240~302FPS</td>
  </tr>
  <tr>
    <td>SRP ON · Atlas ✓</td>
    <td>5001</td>
    <td>12</td>
    <td>1</td>
    <td>2048KB</td>
    <td>241~267FPS</td>
  </tr>
  <tr>
    <td>SRP OFF · Atlas X</td>
    <td>5001</td>
    <td>5001</td>
    <td>112</td>
    <td>1432KB</td>
    <td>121~147FPS</td>
  </tr>
  <tr>
    <td>SRP OFF · Atlas ✓</td>
    <td>5001</td>
    <td>5001</td>
    <td>1</td>
    <td>2048KB</td>
    <td>120~142FPS</td>
  </tr>
  <tr>
    <td colspan="3"><img src="screenshots/스크린샷 2026-12-15 134949.png" width="600"></td>
    <td colspan="3"><img src="screenshots/스크린샷 2026-12-15 135521.png" width="600"></td>
  </tr>
</table>
<table>
  <tr>
    <th colspan="3" width="1200">Frame Debugger 관찰 기록</th>
  </tr>
  <tr>
    <td>학번 : 20230972</td>
    <td>이름 : 김명수</td>
    <td>측정 일시 : 2026. 12. 15.</td>
  </tr>
  <tr>
    <th width="20%">항목</th>
    <th width="40%">SRP ON</th>
    <th width="40%">SRP OFF</th>
  </tr>
  <tr>
    <td>트리에 보이는 항목</td>
    <td>SRP Batch</td>
    <td>Draw Dynamic</td>
  </tr>
  <tr>
    <td>드로우콜 줄 수</td>
    <td>11</td>
    <td>50</td>
  </tr>
  <tr>
    <td></td>
    <td><img src="screenshots/스크린샷 2026-12-15 140819.png" width="400"></td>
    <td><img src="screenshots/스크린샷 2026-12-15 140838.png" width="400"></td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="8" width="1200">성능 측정 기록표</th>
  </tr>
  <tr>
    <td colspan="8">Game View 해상도 : 1920×1080 / Random Seed : 20260401</td>
  </tr>
  <tr>
    <th width="12.5%">맵</th>
    <th width="12.5%">렌더 모드</th>
    <th width="12.5%">텍스처</th>
    <th width="12.5%">청크컬링</th>
    <th width="12.5%">DrawCalls</th>
    <th width="12.5%">SetPass</th>
    <th width="12.5%">Tris</th>
    <th width="12.5%">FPS</th>
  </tr>
  <tr>
    <td>100×100</td>
    <td>Chunk</td>
    <td>Single</td>
    <td>Auto</td>
    <td>2</td>
    <td>5</td>
    <td>8,193</td>
    <td>541.4</td>
  </tr>
  <tr>
    <td>100×100</td>
    <td>Individual</td>
    <td>Single</td>
    <td>Auto</td>
    <td>1,401</td>
    <td>10</td>
    <td>2,801</td>
    <td>647.7</td>
  </tr>
  <tr>
    <td>100×100</td>
    <td>Chunk</td>
    <td>Mixed</td>
    <td>Auto</td>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
  <tr>
    <td>100×100</td>
    <td>Chunk</td>
    <td>Single</td>
    <td>Manual</td>
    <td>2</td>
    <td>5</td>
    <td>12,801</td>
    <td>705.3</td>
  </tr>
  <tr>
    <td>50×50</td>
    <td>SpriteRenderer</td>
    <td>Single</td>
    <td>—</td>
    <td>1451</td>
    <td>7</td>
    <td>2,901</td>
    <td>507.0</td>
  </tr>
  <tr>
    <td>100×100</td>
    <td>Chunk</td>
    <td>Mixed+Atlas</td>
    <td>Auto</td>
    <td>2</td>
    <td>5</td>
    <td>8,193</td>
    <td>502.4</td>
  </tr>
  <tr>
    <td></td>
    <td colspan="2"><img src="screenshots/스크린샷 2026-12-15 225041.png" width="400"></td>
    <td colspan="2"><img src="screenshots/스크린샷 2026-12-15 225102.png" width="400"></td>
    <td colspan="2"><img src="screenshots/스크린샷 2026-12-15 230112.png" width="400"></td>
    <td></td>
  </tr>
</table>
<table>
  <tr>
    <th width="1200">5주차</th>
  </tr>
</table>

| Size | 보이는 영역(유닛) | 화면px/유닛 | 화면px/텍셀 | DrawCalls | SetPass | Tris |
|---|---|---|---|---|---|---|
|       5 |  17.8 × 10.0 |  50.60 | 0.791 |     6 |   13 |   8,348 |
|       7 |  24.9 × 14.0 |  36.14 | 0.565 |     6 |   13 |   8,348 |
|  8.4375 |  30.0 × 16.9 |  29.99 | 0.469 |     6 |   13 |   8,348 |
|      10 |  35.6 × 20.0 |  25.30 | 0.395 |     6 |   13 |   8,348 |
|      12 |  42.7 × 24.0 |  21.08 | 0.329 |     6 |   13 |   8,348 |

| 구성 | UI 이벤트 | DrawCalls | SetPass | 
|---|---|---|---|
| Canvas 3개 분리 | 7 | 13 | 16 |
| Static + Dynamic | 5 | 11 | 15 |

| 에셋 | 생성 도구 (모델) | 생성일 | 프롬프트 | 원본 파일 | 이용약관 |
|---|---|---|---|---|---|
| player_knight | ChatGPT | 2026. 12. 16. | 2번 | `_Raw/769c33cd-218e-4b22-8c0a-b5abf1838d7f.png` | https://openai.com/ko-KR/policies/row-terms-of-use/ |
| enemy_slime | ChatGPT | 2026. 12. 16. | 3번 | `_Raw/2626a3dc-f80a-44ff-826e-fbd7f594a93f.png` | player_knight와 동일 |
| projectile_orb | ChatGPT | 2026. 12. 16. | 4번 | `_Raw/2fad3031-e19b-4ae1-b1f0-009110ef64ac.png` | player_knight와 동일 |
| icon 시트 A | ChatGPT | 2026. 12. 16. | 5번 | `_Raw/905ef851-ddc9-445b-9523-c033f1514ccf.png` | player_knight와 동일 |
| icon 시트 B | ChatGPT | 2026. 12. 16. | 6번 | `_Raw/554a43b1-0134-461f-8b2d-95d051ef4a37` | player_knight와 동일 |

<table>
  <tr>
    <th colspan="5" width="1200">에디터 성능 측정 (0~11초)</th>
  </tr>
  <tr>
    <th width="20%">구분</th>
    <th width="20%">DrawCalls</th>
    <th width="20%">SetPass</th>
    <th width="20%">Tris</th>
    <th width="20%">FPS</th>
  </tr>
  <tr>
    <td>기존 에셋 1회</td>
    <td>12.86</td>
    <td>16.00</td>
    <td>5774.95</td>
    <td>814.19</td>
  </tr>
  <tr>
    <td>기존 에셋 2회</td>
    <td>12.91</td>
    <td>16.00</td>
    <td>8387.00</td>
    <td>832.66</td>
  </tr>
  <tr>
    <td>AI 에셋 1회</td>
    <td>13.00</td>
    <td>16.00</td>
    <td>8387.45</td>
    <td>855.63</td>
  </tr>
  <tr>
    <td>AI 에셋 2회</td>
    <td>12.59</td>
    <td>15.27</td>
    <td>8004.09</td>
    <td>855.92</td>
  </tr>
</table>

<table>
  <tr>
    <th colspan="3" width="1200">브라우저 성능 측정</th>
  </tr>
  <tr>
    <th width="33.33%">항목</th>
    <th width="33.33%">기존</th>
    <th width="33.33%">AI</th>
  </tr>
  <tr>
    <td>로딩 (s)</td>
    <td>220 ms</td>
    <td>215 ms</td>
  </tr>
  <tr>
    <td>전송량 (MB)</td>
    <td>71.5MB</td>
    <td>71.5MB</td>
  </tr>
  <tr>
    <td>FPS</td>
    <td>60.0</td>
    <td>60.0</td>
  </tr>
  <tr>
    <td>p95 (ms)</td>
    <td>43.50 ms</td>
    <td>44.90 ms</td>
  </tr>
  <tr>
    <td colspan="3"><img src="screenshots/스크린샷 2026-12-16 012212.png" width="400"></td>
  </tr>
  <tr>
    <td colspan="3"><img src="screenshots/스크린샷 2026-12-16 022209.png" width="400"></td>
  </tr>
</table>

6주차

| 색 | 출처 | 쓰인 곳 수 | 어디 |
|---|---|---|---|
| #383D52 | 하드코딩 | 7 | Item2, Card0, Item1, Item0 … |
| #000000 | 하드코딩 | 4 | LevelUpPanel, TopBar, GameOverPanel, ShopPanel |
| #1A1A1A | 하드코딩 | 2 | BG |
| #1F1F2E | 하드코딩 | 2 | Window |
| #2E73BF | 하드코딩 | 1 | ShopButton |
| #CC2626 | 하드코딩 | 1 | F |
| #804040 | 하드코딩 | 1 | CloseButton |
| #4CB24C | 하드코딩 | 1 | RestartBtn |
| #3399FF | 하드코딩 | 1 | F |
| #0D0D1A | 하드코딩 | 1 | Camera 배경 |

| 지점 | Linear | Gamma |
|---|---|---|
| A 회색 25% (64) | 64, 64, 64 | — |
| A 회색 50% (128) | 128, 128, 128 | — |
| A 회색 75% (191) | 191, 191, 191 | — |
| B 라이트 1개 (중심) | 186, 186, 186 | — |
| B 라이트 1개 (중심에서 1.5) | 93, 93, 93 | — |
| B 라이트 2개 겹침 (각각 1.5) | 128, 128, 128 | — |
| C 빨강 α0.5 (흰 바탕) | 255, 188, 188 | — |
| C 빨강+초록 겹침 | 188, 225, 138 | — |
| D sRGB ON  주황 | 224, 122, 48 | — |
| D sRGB OFF 주황 | 241, 184, 120 | — |

| 지점 | Linear | Gamma |
|---|---|---|
| A 회색 25% (64) | 64, 64, 64 | 64, 64, 64 |
| A 회색 50% (128) | 128, 128, 128 | 128, 128, 128 |
| A 회색 75% (191) | 191, 191, 191 | 191, 191, 191 |
| B 라이트 1개 (중심) | 186, 186, 186 | 127, 127, 126 |
| B 라이트 1개 (중심에서 1.5) | 93, 93, 93 | 64, 64, 64 |
| B 라이트 2개 겹침 (각각 1.5) | 128, 128, 128 | 127, 127, 127 |
| C 빨강 α0.5 (흰 바탕) | 255, 188, 188 | 255, 128, 128 |
| C 빨강+초록 겹침 | 188, 225, 138 | 128, 191, 64 |
| D sRGB ON  주황 | 224, 122, 48 | 224, 122, 48 |
| D sRGB OFF 주황 | 241, 184, 120 | 224, 122, 48 |

| 역할 | HEX | H | S | V | 흑백 |
|---|---|---|---|---|---|
| Main | #20232B | 224° | 27 | 17 | 14% |
| Sub1 | #343845 | 224° | 24 | 27 | 22% |
| Sub2 | #405080 | 224° | 50 | 50 | 32% |
| Accent | #FACD4B | 44° | 70 | 98 | 82% |
| Danger | #E5484D | 358° | 69 | 90 | 50% |
| Text | #EBEEF7 | 224° | 5 | 97 | 93% |

| 방법 | ON DrawCalls | ON SetPass | ON SRP Batch 경유 | OFF DrawCalls | OFF SetPass |
|---|---|---|---|---|---|
| 기준 (벤치 없음) | 10 | 15 | 3 | 8 | 15 |
| ① 틴트 없음 (흰색 100개) | 110 | 15 | 103 | 8 | 15 |
| ② SpriteRenderer.color | 110 | 15 | 103 | 8 | 15 |
| ③ material.color (복제 100개) | 110 | 15 | 103 | 109 | 116 |
| ④ MaterialPropertyBlock | 110 | 116 | 3 | 14 | 21 |

#3-1 렌더링 비용 — DrawCalls / SetPass / Tris
| 장면 | 5주차 | 6주차 색 + 영문 폰트 | 6주차 |
|---|---|---|---|
| 전투 HUD | 9 / 16 / 8,388 | 10 / 17 / 8,394 | 8 / 15 / 8,388 |
| 상점 열림 | 15 / 22 / 8,604 | 19 / 26 / 8,622 | 13 / 18 / 8,604 |

#3-2 가독성 — 바닥과의 명도 대비 (3:1 이상 권장)
| 대상 | 5주차 | 6주차 · 전역 조명 하나 | 6주차 · 조명 분리 |
|---|---|---|---|
| Player | 3.00 ⚠ | 2.67 ⚠ | 3.42 |
| Enemy | 3.33 | 2.92 ⚠ | 3.79 |
| Projectile | 4.40 | 3.66 | 4.94 |
| 바닥 실제 색(타일×틴트×조명) | #2A2E39 | #141C39 | #141C39 |

#3-3 화면 값 — 출력 화면의 흑백 밝기
| 지점 | 5주차 | 6주차 |
|---|---|---|
| 화면 평균 | 18% | 12% |
| 바닥 | 18% | 12% |
| HUD 띠 (반투명) | 14% | 12% |
| 상점 뒤 막 (반투명) | 11% | 11% |

#3-4 색 공간 — 같은 게임 화면 (6주차 상태 / 바닥·HUD 띠는 5주차 상태도)
| 지점 | Linear | Gamma |
|---|---|---|
| 화면 평균 | 12% | 17% |
| 바닥 | 12% | 12% |
| HUD 띠 (반투명) | 12% | 12% |
| 상점 뒤 막 (반투명) | 11% | 12% |
| 5주차 바닥 | 18% | 8% |
| 5주차 HUD 띠 (검정 α0.35) | 14% | 5% |
| 5주차 상점 뒤 막 (검정 α0.6) | 11% | 7% |

#측정 #1 — 색 공간 비교

| 측정 #1 | Linear | Gamma |
|---|---|---|
| B 라이트 1개 중심 | 186, 186, 186 | 127, 127, 126 |
| B 라이트 2개 겹침 | 128, 128, 128 | 127, 127, 127 |
| D sRGB OFF | 241, 184, 120 | 224, 122, 48 |

#측정 #2 — SetPass

| 측정 #2 SetPass | ON | OFF |
|---|---|---|
| ② SpriteRenderer.color | 15 | 15 |
| ③ material.color | 15 | 116 |
| ④ MPB | 116 | 21 |

#측정 #3-1 — 상점 DC / SetPass

| 측정 횟수 | ⓐ 5주차 | ⓑ 색+영문 | ⓒ 6주차 |
|---|---|---|---|
| 1회 | 15 / 22 | 19 / 26 | 13 / 18 |
| 2회 | 9 / 16 | 10 / 17 | 8 / 15 |

#측정 #3-2 — Player 대비

| #3-2 Player 대비 | 값 |
|---|---|
| 5주차 | 3.00 ⚠ |
| 전역 조명 하나 | 2.67 ⚠ |
| 조명 분리 | 3.42 |

[6주차 아트 가이드](Assets/CG2Week6/ArtGuide/ArtGuide.md)<br><img src="Assets/CG2Week6/ArtGuide/palette_swatch.png" width="400"><br>

<table>
  <tr>
    <th colspan="4" width="1200px">스크린샷</th>
  </tr>
  <tr>
    <td width="25%"><img src="screenshots/스크린샷 2026-12-16 043511.png" width="300"></td>
    <td width="25%"><img src="screenshots/스크린샷 2026-12-16 043531.png" width="300"></td>
    <td width="25%"><img src="screenshots/스크린샷 2026-12-16 043540.png" width="300"></td>
    <td width="25%"><img src="screenshots/스크린샷 2026-12-16 043546.png" width="300"></td>
  </tr>
  <tr>
    <td colspan="4"><img src="Assets/CG2Week6/Captures/preview_던전_(분할_보색)_040612.png" width="1200"></td>
  </tr>
</table>

7주차
| 대상 | 메인 텍스처 (_MainTex) | 보조 텍스처 (Secondary) | 머티리얼 |
|---|---|---|---|
| ① 공 (정답 노멀) | lab_sphere.png (64×64) | _NormalMap = lab_sphere_n | Universal Render Pipeline/2D/Sprite-Lit-Default |
| ② 기사 A 노멀 없음 | lab_knight_flat.png (64×64) | 없음 | Universal Render Pipeline/2D/Sprite-Lit-Default |
| ③ 기사 B 노멀 있음 | lab_knight.png (64×64) | _NormalMap = lab_knight_n | Universal Render Pipeline/2D/Sprite-Lit-Default |
| ④ 기사 C sRGB ON | lab_knight_srgb.png (64×64) | _NormalMap = lab_knight_srgb_n | Universal Render Pipeline/2D/Sprite-Lit-Default |
| ⑤ 벽돌 (밝기 방법) | lab_bricks.png (128×128) | _NormalMap = lab_bricks_n | Universal Render Pipeline/2D/Sprite-Lit-Default |

| 지점 | 색 R, G, B | 방향 X, Y, Z | 뜻 |
|---|---|---|---|
| 가운데 | 128, 128, 255 | +0.00, +0.00, +1.00 | 화면 쪽(정면)을 본다 |
| 왼쪽 끝 | 8, 128, 173 | -0.94, +0.00, +0.36 | 왼쪽을 본다 |
| 오른쪽 끝 | 246, 128, 173 | +0.93, +0.00, +0.36 | 오른쪽을 본다 |
| 위쪽 끝 | 128, 246, 173 | +0.00, +0.93, +0.36 | 위를 본다 |
| 아래쪽 끝 | 128, 8, 173 | +0.00, -0.94, +0.36 | 아래를 본다 |
| 바깥 (투명) | 128, 128, 255 | +0.00, +0.00, +1.00 | 그림 없음 → 평평한 값 |

| 대상 | 빛 ← : 왼쪽 / 오른쪽 | 빛 → : 왼쪽 / 오른쪽 | 입체감 점수 | 전체 평균 ← / → |
|---|---|---|---|---|
| ① 공 (정답 노멀) | 179 / 106 | 103 / 178 | **74.0** | 143 / 140 |
| ② 기사 A 노멀 없음 | 113 / 100 | 107 / 103 | **4.3** | 106 / 105 |
| ③ 기사 B 노멀 있음 | 113 / 78 | 92 / 107 | **24.7** | 96 / 99 |
| ④ 기사 C sRGB ON | 117 / 96 | 54 / 73 | **20.0** | 106 / 63 |
        입체감 점수 = (빛 ← 일 때 왼−오 − 빛 → 일 때 왼−오) ÷ 2 → 빛을 따라 밝은 면이 얼마나 옮겨 가나
        ② 노멀 맵 없음도 0이 아닌 이유: 모든 픽셀이 '정면'을 보는 평평한 노멀을 받는다 → 조명에 가까운 픽셀이 조금 더 정면으로 빛을 받는다(기준값)
        ⑤ 벽돌은 좌우가 같은 반복 무늬라 이 점수로 재지 않는다 → 조명을 끌며 줄눈 모서리가 빛 쪽으로 밝아지는지 눈으로 본다
        전체 평균 ← / → : 같아야 정상. 한쪽만 어두우면 노멀 맵이 한쪽으로 기울어 있다는 뜻(sRGB 실수)
        측정 조명: 거리 감쇠 없음(반경 안쪽 = 바깥쪽) · 세기 1 · Normal Map Distance 2.5 · 대상 폭의 1.3배 거리
        비교 그림: Assets/CG2Week7/Captures/measure1_lab_left_right.png (위 줄 = 빛 ← · 아래 줄 = 빛 →)

#2 노멀 맵 만드는 방법 비교 — 세 방법 모두 세기 6 · 경사 12px · 디테일 0.2
| 그림 | 방법 | 평균 기울기 | 울퉁불퉁 (안쪽 30° 넘게 기운 픽셀) | 빛 ← 일 때 왼쪽 − 오른쪽 (캐릭터만) |
|---|---|---|---|---|
| 플레이어 | 밝기 | 43° | 74% | -4 |
| 플레이어 | 외곽 | 24° | 8% | +8 |
| 플레이어 | 혼합 | 30° | 22% | +8 |
| 적 | 밝기 | 19° | 31% | +11 |
| 적 | 외곽 | 20° | 6% | +19 |
| 적 | 혼합 | 23° | 18% | +21 |
| 벽 타일 | 밝기 | 14° | 19% | — |
| 벽 타일 | 외곽 | 0° | 0% | — |
| 벽 타일 | 혼합 | 3° | 0% | — |
        평균 기울기: 표면이 정면에서 평균 몇 도 기울었나 · 울퉁불퉁: 안쪽 픽셀 중 30° 넘게 기운 비율 · 왼쪽 − 오른쪽: 미리보기 명암 차(클수록 입체적)
        비교 그림: Assets/CG2Week7/Captures/method_769c33cd-218e-4b22-8c0a-b5abf1838d7f_player.png, Assets/CG2Week7/Captures/method_2626a3dc-f80a-44ff-826e-fbd7f594a93f_enemy.png, Assets/CG2Week7/Captures/method_tile_wall_32.png  (줄 = 밝기 · 외곽 · 혼합, 칸 = 원본 · 노멀 맵 · 빛 ← · 빛 →)

| 그림 | 스프라이트 | 보조 텍스처 이름 | 노멀 맵 | 판정 |
|---|---|---|---|---|
| 플레이어 | 769c33cd-218e-4b22-8c0a-b5abf1838d7f_player.png | _NormalMap | 769c33cd-218e-4b22-8c0a-b5abf1838d7f_player_n.png | ✓ |
| 적 | 2626a3dc-f80a-44ff-826e-fbd7f594a93f_enemy.png | _NormalMap | 2626a3dc-f80a-44ff-826e-fbd7f594a93f_enemy_n.png | ✓ |
| 투사체 | 2fad3031-e19b-4ae1-b1f0-009110ef64ac_projectile.png | _NormalMap | 2fad3031-e19b-4ae1-b1f0-009110ef64ac_projectile_n.png | ✓ |
| 벽 타일 | tile_wall_32.png | _NormalMap | tile_wall_32_n.png | ✓ |
| 바닥 타일 | tile_ground_32.png | _NormalMap | tile_ground_32_n.png | ✓ |

#3-1 입체감 — 측정 조명(거리 감쇠 없음 · 세기 1 · Distance 1)을 대상 왼쪽/오른쪽 1.3유닛에 두고 잰 밝기
| 대상 | 조명 설정 | 빛 ← : 왼쪽 / 오른쪽 | 빛 → : 왼쪽 / 오른쪽 | 입체감 점수 |
|---|---|---|---|---|
| 플레이어 | Disabled (노멀 맵 무시) | 118 / 134 | 118 / 134 | **0.0** |
| 플레이어 | Accurate (노멀 맵 사용) | 101 / 94 | 78 / 112 | **20.5** |
| 적 (가장 가까운) | Disabled (노멀 맵 무시) | 133 / 128 | 133 / 128 | **0.0** |
| 적 (가장 가까운) | Accurate (노멀 맵 사용) | 115 / 92 | 95 / 110 | **19.1** |

#3-2 비용 — 테스트 조명 하나 (Stats 창과 같은 값)
| 조건 | DrawCalls | SetPass | 렌더 텍스처 수 | 렌더 텍스처 메모리 |
|---|---|---|---|---|
| ⓐ 테스트 조명 없음 | 10 | 15 | 23 | 66.0 MB |
| ⓑ 조명 · Normal Maps Disabled | 12 | 17 | 23 | 66.0 MB |
| ⓒ 조명 · Fast | 16 | 19 | 26 | 67.7 MB |
| ⓓ 조명 · Accurate | 16 | 19 | 26 | 67.7 MB |

#3-3 텍스처 메모리 — 노멀 맵 파일
| 그림 | 원본 (크기 · 포맷 · 메모리) | 노멀 맵 (포맷 · 메모리) |
|---|---|---|
| 플레이어 | 64×64 · RGBA32 · 16 KB | RGB24 · 12 KB |
| 적 | 48×48 · RGBA32 · 9 KB | RGB24 · 6.8 KB |
| 투사체 | 24×24 · RGBA32 · 2.3 KB | RGB24 · 1.7 KB |
| 벽 타일 | 128×128 · RGBA32 · 64 KB | RGBA32 · 64 KB |
| 바닥 타일 | 256×64 · RGBA32 · 64 KB | RGBA32 · 64 KB |
| 합계 | 155.3 KB | **+148.4 KB** |

| 측정 | 적을 값 |
|---|---|
| #1 실험 씬 | 기사 A: 4.3 / 기사 B: 24.7 / 기사 C: 20.0 |
| #1 전체 평균 (빛 ← / →) | 기사 A: 106 / 105, 기사 B: 96 / 99, 기사 C: 106 / 63 |
| #3-1 플레이어 | Disabled: 0.0 / Accurate: 20.5 |
| #3-2 비용 ⓑ | DrawCalls: 12 / SetPass: 17 / 메모리: 66.0 MB |
| #3-2 비용 ⓓ | DrawCalls: 16 / SetPass: 19 / 메모리: 67.7 MB |
| 차이 (ⓓ − ⓑ) | DrawCalls: +4 / SetPass: +2 / 메모리: +1.7 MB |

<table>
  <tr>
    <th colspan="3" width="1200px">스크린샷</th>
  </tr>
  <tr>
    <td width="33%"><img src="Assets/CG2Week7/Captures/measure1_lab_left_right.png" width="400"></td>
    <td width="33%"><img src="Assets/CG2Week7/Captures/method_tile_wall_32.png" width="400"></td>
    <td width="33%"><img src="Assets/CG2Week7/Captures/week7_normalmap_before_after.png" width="400"></td>
  </tr>
  <tr>
    <td colspan="3"><img src="screenshots/녹음 2026-12-16 050308.gif" width="800"></td>
  </tr>
</table>

8주차

[측정] #1 7주차 화면 — 고정 카메라 · 캐릭터 숨김 · 게임 정지
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| 7주차 밤 장면 | 2 | 6 | 36 | **34** | 0.0% |
| 그림 | 평균 반사율 |
|---|---|
| 바닥 tile_ground_32 | **2.8%** |
| 벽 tile_wall_32 | **8.6%** |
        읽는 법: 화면 값 = 그림 × 빛. 바닥이 받은 빛의 몇 %만 되돌려 주는지가 반사율이다
        ── 다음 ── Stop → 1-2

[실습] 1-2 그림 다시 칠하기 — 픽셀만 바꾼다 (슬라이스 · 타일 · 노멀 맵 연결은 그대로)
| 그림 | 반사율 전 | 반사율 후 | 원본 백업 |
|---|---|---|---|
| 바닥 tile_ground_32.png | 2.8% | 48.1% | 만듦 |
| 벽 tile_wall_32.png | 8.6% | 36.7% | 만듦 |
        테마 Apply Scene Tone 끔 · 타일맵 색 흰색 — 이제 어둠과 색은 조명이 정한다
        ── 다음 ── (직접) Global Light 2D · CG2 Entity Light 의 Color와 Intensity를 바꾼다 → 1-3

[검증] 1-3 환경광
| 항목 | 값 | 판정 |
|---|---|---|
| 테마 Apply Scene Tone | 꺼짐 | ✓ |
| 바닥 조명 Intensity | 0.06 | ✓ |
| 바닥 조명 Color | R 0.75 · G 0.82 · B 1.00 | ✓ |
| 캐릭터 조명 Intensity | 0.20 | ✓ |
        ── 다음 ── Play → 1-4

[측정] #2 환경광 세기 — 방향 있는 조명 끔 · 바닥만 · 화면 값 0~255
| Global Light 2D Intensity | 바닥 화면 값 | 조명이 쓸 수 있는 폭 (255 − 바닥) |
|---|---|---|
| 1.00 | 168 | **87** |
| 0.50 | 122 | **133** |
| 0.25 | 88 | **167** |
| 0.10 | 56 | **199** |
| 0.06 (지금 값) | 42 | **213** |
        읽는 법: 환경광이 낮을수록 횃불이 밝힐 수 있는 폭이 넓다. 폭이 곧 명암이다
        ── 다음 ── Stop → (직접) Test Light를 횃불로 → 2-1

[검증] 2-1 횃불 'Torch'
| 항목 | 값 | 판정 |
|---|---|---|
| 이름 | Torch | ✓ |
| Color | R 1.00 · G 0.67 · B 0.35 | ✓ |
| Intensity | 2.5 | ✓ |
| Radius Outer | 9.0 | ✓ |
| Falloff Strength | 0.15 | ✓ |
| 위치 | (-5.0, 0.0) | ✓ |
| Normal Maps | Accurate · Distance 1.0 | ✓ |
        깜빡임(CG2Torch)과 비교 키(L · K)를 붙였다. 마우스 따라가기는 뗐다
        ── 다음 ── 2-2

[실습] 2-2 가로등 — 부채꼴 빛 두 개
| 이름 | 위치 | 각도 Inner / Outer | Radius | Intensity |
|---|---|---|---|---|
| Street Lamp 1 | (-9.0, 4.5) | 20° / 100° | 9 | 1.8 |
| Street Lamp 2 | (9.0, -4.5) | 20° / 100° | 9 | 1.8 |
        ── 다음 ── 2-3

[실습] 2-3 투사체 불빛 — Assets/StarterProject/Prefabs/Projectile.prefab 안 'Projectile Glow' 만듦
        Radius 2.5 · Intensity 1.5 · Normal Maps Disabled · Shadows 끔 — 많이 생기는 빛이라 가장 싼 설정으로 둔다
        ── 다음 ── Play → 2-4

[측정] #3 조명 전후 — 고정 카메라 · 캐릭터 숨김 · 그림자 끔
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| ⓐ 7주차 화면 | 40 | 70 | 182 | **142** | 0.0% |
| ⓑ 환경광만 | 36 | 42 | 45 | **9** | 0.0% |
| ⓒ 조명 켬 | 41 | 80 | 183 | **142** | 0.0% |
| 비교 | 눈에 띄게 바뀐 면적 (화면 값 30 이상 차이) |
|---|---|
| ⓑ → ⓒ 조명을 켰을 때 | **58.5%** |
| ⓐ → ⓒ 7주차 화면과 비교 | **9.3%** |
| ⓒ 색 — 따뜻한 픽셀 / 푸른 픽셀 | 61.5% / 1.0% |
        ── 다음 ── Stop → 3-1

[실습] 3-1 기둥 6개 — 벽 타일 70칸 추가 (Tilemap_Wall · 충돌도 함께 생긴다)
        아직 그림자는 없다. 벽이 빛을 가린다는 정보를 Unity에 알려 주지 않았다
        ── 다음 ── (직접) Tilemap_Wall 선택 → Add Component → Shadow Caster 2D → 3-2

[검증] 3-2 그림자 — 벽 쪽
| 항목 | 값 | 판정 |
|---|---|---|
| Shadow Caster 2D | 있음 | ✓ |
| Casting Source | CompositeCollider2D | ✓ |
| 그림자 도형 수 | 18 | ✓ |
| Casting Option | CastShadow | ✓ |
[검증] 3-2 그림자 — 조명 쪽
| 조명 | Shadows | Strength | Softness | 판정 |
|---|---|---|---|---|
| Street Lamp 2 | 켬 | 1.00 | 0.30 | ✓ |
| Torch | 켬 | 1.00 | 0.30 | ✓ |
| Street Lamp 1 | 켬 | 1.00 | 0.30 | ✓ |
        ── 다음 ── 모두 ✓이면 Play → 3-3

[측정] #4 그림자 전후 — 같은 조명 · 고정 카메라 · 캐릭터 숨김
| 화면 | 어두운 쪽 5% | 가운데 | 밝은 쪽 5% | 명암 폭 | 하얗게 날아감 |
|---|---|---|---|---|---|
| ⓒ 그림자 끔 | 40 | 71 | 163 | **123** | 0.0% |
| ⓓ 그림자 켬 | 39 | 50 | 163 | **124** | 0.0% |
| 그늘 (ⓒ → ⓓ에서 화면 값이 30 이상 낮아진 곳) | 값 |
|---|---|
| 그늘 면적 | **11.7%** |
| 그늘 자리 밝기 끔 → 켬 | 89 → 44 |
| 그늘 깊이 | **51%** |
        ── 다음 ── Stop → 4-1

[측정] #5 그림자 방향 — 횃불 하나 · 임시 기둥 하나(1.5유닛) · 기둥 중심에서 그림자 무게중심까지
| 횃불 위치 (기둥 기준) | 빛이 오는 방향 | 그림자가 뻗은 방향 | 차이 | 그림자 넓이 |
|---|---|---|---|---|
| 왼쪽 3유닛 | 180° | 0° | **180°** | 3.4% |
| 오른쪽 3유닛 | 0° | 180° | **180°** | 3.2% |
| 위쪽 3유닛 | 90° | -90° | **180°** | 3.2% |
| 아래쪽 3유닛 | -90° | 91° | **179°** | 3.3% |
| 왼쪽 1.5유닛 | 180° | 0° | **180°** | 10.3% |
| 왼쪽 5유닛 | 180° | 4° | **176°** | 0.8% |
        읽는 법: 그림자는 빛의 정반대쪽(차이 180°)으로 뻗고, 빛이 가까울수록 넓어진다
        ── 다음 ── Stop → 4-3

[측정] #6 조명과 그림자의 비용 — Game 뷰 900×506 · 게임 정지 · 캐릭터 숨김
| 조건 | 조명 수 | 그림자 조명 수 | DrawCalls | SetPass | 렌더 텍스처 수 | 렌더 텍스처 메모리 |
|---|---|---|---|---|---|---|
| ⓐ 환경광만 | 0 | 0 | 10 | 15 | 22 | 66.0 MB |
| ⓑ 우리 조명 · 그림자 끔 | 4 | 0 | 19 | 24 | 25 | 67.7 MB |
| ⓒ 우리 조명 · 횃불과 랜턴만 그림자 | 4 | 2 | 35 | 64 | 29 | 69.4 MB |
| ⓓ 우리 조명 · 전부 그림자 | 4 | 4 | 51 | 104 | 33 | 71.2 MB |
| ⓔ ⓓ + 조명 8개 · 그림자 끔 | 12 | 4 | 67 | 120 | 33 | 71.2 MB |
| ⓕ ⓓ + 조명 8개 · 그림자 켬 | 12 | 12 | 131 | 280 | 49 | 78.1 MB |
| ⓖ ⓓ + 조명 16개 · 그림자 켬 | 20 | 20 | 211 | 456 | 65 | 85.1 MB |
        읽는 법: 조명 수보다 그림자 조명 수가 비용을 더 키운다. 그림자는 꼭 필요한 조명에만 켠다
        ── 다음 ── 5-2

[검증] 8주차 체크포인트 — 경고 0개
        [필드]   ✓ 바닥 반사율 48.1%  ✓ 환경광 0.06  ✓ 캐릭터 조명 0.20
        [조명]   ✓ 횃불  ✓ 가로등 2개  ✓ 플레이어 랜턴
        [그림자] ✓ Shadow Caster 2D  ✓ 도형 18개  ✓ 그림자 조명 4개
        [색 공간] ✓ Linear
        [측정]   ✓ #1  ✓ #2  ✓ #3  ✓ #4  ✓ #5  ✓ #6
                 ✓ 명암 폭 34 → 142
                 ✓ 그늘 면적 9.3% · 깊이 47%
        [README] ✓ 전·후 캡처
        체크포인트: Shadow Caster 2D가 정상 연동되어 빛 가림에 의한 그림자가 자연스럽게 생성되는가?

<table>
  <tr>
    <th colspan="2" width="1200px">스크린샷</th>
  </tr>
  <tr>
    <td width="50%"><img src="Assets/CG2Week8/Captures/week8_before_after.png" width="600"></td>
    <td width="50%"><img src="screenshots/녹음 2026-12-16 064158.gif" width="400"></td>
  </tr>
</table>

10주차

[측정] #1 지금의 피격 플래시 — 가장 가까운 적 · HitReceiver.OnHit() 호출 · 게임 정지
| 항목 | 맞기 전 | 맞은 직후 |
|---|---|---|
| SpriteRenderer.color | (1, 1, 1) | (1, 1, 1) |
| 그림 안 평균 밝기 (0~255) | 62 | 62 |
| 그림 안에서 30 이상 바뀐 픽셀 | — | **0.0%** |
        읽는 법: SpriteRenderer.color는 원래 색에 곱하는 값이다. 흰색(1, 1, 1)을 곱하면 아무것도 바뀌지 않는다
        ── 다음 ── Stop → (직접) Sprite Lit Shader Graph 만들기 → 1-2

[측정] #3 어두운 곳의 플래시 — 측정용 적 그림 3곳 · FlashAmount 1 · 그림 안 평균 밝기 (0~255)
| 자리 | 플래시 없음 | 흰색 (Intensity 0) | Intensity 1 | Intensity 2 |
|---|---|---|---|---|
| 횃불 옆 (밝은 곳) | 135 | 252 | 255 | **255** |
| 기둥 그늘 | 79 | 171 | 255 | **255** |
| 조명 밖 (어두운 곳) | 54 | 121 | 240 | **255** |
        읽는 법: Sprite Lit은 Base Color에 조명을 곱한다. 흰색(1)도 어두운 곳에서는 회색이 된다. 1보다 큰 HDR 색을 주면 어두운 곳에서도 하얗다
        ── 다음 ── Stop → 3단계 (직접) FlashColor Mode = HDR · 노멀 맵 노드

[측정] #5 피격 신호 → GPU 플래시 — 가장 가까운 적 · HitReceiver.OnHit()
| 항목 | 값 |
|---|---|
| 신호 직후 _FlashAmount | 1.00 |
| 그림 안 평균 밝기 맞기 전 → 직후 | 114 → 255 |
| 그림 안에서 30 이상 바뀐 픽셀 | **99.8%** (측정 #1: 0.0%) |
| 게임이 멈춘 상태에서 0으로 돌아오기까지 | 약 119 ms · 40프레임 (프레임 수는 PC 속도에 따라 다르다) |
| 프레임마다 _FlashAmount | 0.97 → 0.94 → 0.92 → 0.90 → 0.87 → 0.85 → 0.83 → 0.81 → 0.79 → 0.76 → 0.73 → 0.71 |
        읽는 법: 스크립트는 숫자 하나(_FlashAmount)만 바꾼다. 색을 섞는 계산은 GPU가 픽셀마다 한다
        ── 다음 ── 5-2

[측정] #6 적 20마리 — 값 넣는 방법별 비용 · 방향 있는 조명 끔 · 게임 정지
| 방법 | DrawCalls | SetPass | SRP Batcher 호출 | 새로 생긴 머티리얼 |
|---|---|---|---|---|
| ⓐ Sprite-Lit-Default 공유 | 27 | 16 | 20 | 0 |
| ⓑ M_HitFlash 공유 | 27 | 16 | 20 | 0 |
| ⓒ 한 마리만 피격 중 (MaterialPropertyBlock) | 27 | 17 | 19 | 0 |
| ⓓ 20마리 모두 MaterialPropertyBlock | 10 | 16 | 2 | 0 |
| ⓔ 20마리 모두 .material 복제 | 27 | 16 | 20 | 20 |
        읽는 법: .material은 렌더러마다 머티리얼을 복사한다. MaterialPropertyBlock은 복사 없이 값만 얹는다
        ── 다음 ── 5-3

<table>
  <tr>
    <th colspan="3" width="1200px">사진</th>
  </tr>
  <tr>
    <td width="33%"><img src="Assets/CG2Week10/Captures/week10_hit_before_after.png" width="300"></td>
    <td width="33%"><img src="screenshots/스크린샷 2026-12-16 155223.png" width="300"></td>
    <td width="33%"><img src="screenshots/녹음 2026-12-16 150640.gif" width="300"></td>
  </tr>
</table>

11주차
[측정] #1 지금 적이 죽는 모습 — 가장 가까운 적 · Health.TakeDamage(최대 체력)
| 죽은 뒤 프레임 | 시간 | 오브젝트 | 그림 안에 남은 픽셀 |
|---|---|---|---|
| 0 (죽기 직전) | 0 ms | 켜짐 | 100.0% |
| 1 | 39 ms | 꺼짐 | 0.0% |
| 2 | 60 ms | 꺼짐 | 0.0% |
| 3 | 75 ms | 꺼짐 | 0.0% |
| onDeath 호출 | 1번 | | |
        읽는 법: 죽은 다음 프레임에 그림이 0%가 된다 — 사라지는 과정이 없다. EnemyAI.OnDeath가 바로 SetActive(false)를 한다
        ── 다음 ── Stop → 1-2

[측정] #3 경계 발광 — 측정용 스프라이트 · 게임 정지
① 두께 — 진행도 0.5 · EdgeColor 주황 Intensity 3 · 횃불 옆 (밝은 곳)
| EdgeWidth | 0 | 0.04 | 0.08 | 0.16 |
|---|---|---|---|---|
| 그림 안에서 빛나는 픽셀 | 0.0% | 10.8% | 21.5% | 41.9% |
| 그림 안에 남은 픽셀 | 62.4% | 62.4% | 62.4% | 62.4% |
② 움직임 — EdgeWidth 0.08
| 진행도 | 0 | 0.3 | 0.6 |
|---|---|---|---|
| 빛나는 픽셀 | 0.0% | 11.2% | 20.0% |
| 남은 픽셀 | 100.0% | 94.8% | 39.7% |
| 0.3에서 빛나던 픽셀 → 0.6에서 지워짐 | | | 100.0% |
| 0.3에서 빛나던 픽셀 → 0.6에서도 빛남 | | | 0.0% |
③ 밝기 — 진행도 0.4 · EdgeWidth 0.08 · 경계 픽셀의 평균 화면 값(빨강 · 0~255)
| 자리 | 몸 (원래) | 주황 Intensity 0 | Intensity 1 | Intensity 2 | Intensity 3 |
|---|---|---|---|---|---|
| 횃불 옆 (밝은 곳) | 78 | 200 | 224 | 236 | 245 |
| 조명 밖 (어두운 곳) | 25 | 86 | 117 | 159 | 203 |
        읽는 법: ① 두께만큼 빛나는 띠가 넓어진다 ② 빛나던 자리는 다음에 지워진다 — 띠가 지워지는 쪽 앞에서 함께 움직인다
                 ③ Sprite Lit은 Base Color에 조명을 곱한다 — 어두운 곳에서도 빛나 보이려면 Intensity를 올린다(10주차와 같다)
        그림: Assets/CG2Week11/Captures/week11_edge_moves.png (진행도 0 · 0.3 · 0.6)
        ── 다음 ── Stop → 4단계

[측정] #4 사망 → 소멸 — 가장 가까운 적 · Health.TakeDamage(최대 체력) · 게임 진행 중
| 시점 | 시간 | _DissolveAmount | 그림 안에 남은 픽셀 | 오브젝트 | 물리 (Rigidbody2D.simulated) |
|---|---|---|---|---|---|
| 0% 지점 | 26 ms | 0.03 | 100.0% | 켜짐 | 꺼짐 |
| 25% 지점 | 223 ms | 0.28 | 89.9% | 켜짐 | 꺼짐 |
| 50% 지점 | 397 ms | 0.50 | 47.8% | 켜짐 | 꺼짐 |
| 75% 지점 | 605 ms | 0.76 | 4.6% | 켜짐 | 꺼짐 |
| 꺼지기 직전 | 790 ms | 0.99 | 0.0% | 켜짐 | 꺼짐 |
| 꺼짐 (풀로) | 805 ms | 1.00 | — | 꺼짐 | — |
| 풀 | 이 적이 풀의 쉬는 줄에 있다: 예 · 쉬는 적 (IdleCount) 23 → 24 · 사용 중 (ActiveCount) 2 → 1 | | | | |
| 판정 | ✓ 사라지는 과정이 보이고, 다 지운 뒤 풀로 돌아갔다 | | | | |
        읽는 법: 진행도가 게임 시간에 맞춰 0 → 1로 오르는 동안 남은 픽셀이 줄고, 1이 된 뒤에 꺼진다. 물리는 죽는 순간 꺼진다
        그림: Assets/CG2Week11/Captures/week11_death_frames.png (소멸 0% · 25% · 50% · 75% · 끝)
        ── 다음 ── 5-1

[측정] #5 여러 마리 — 가까운 적 4마리 · A 처치 → 0.3초 뒤 B 처치 · C는 그대로 · D는 한 프레임에 세 번 처치
① 각자의 진행도 — A가 죽고 0.6초 뒤 같은 프레임에 읽음
| 적 | 한 일 | _DissolveAmount | 머티리얼 |
|---|---|---|---|
| A | 0초에 처치 | 0.75 | M_Dissolve (Instance) |
| B | 0.3초에 처치 | 0.32 | M_Dissolve (Instance) |
| C | 그대로 | 0.00 | M_Dissolve (Instance) |
| D | 0.3초에 처치 (세 번) | 0.32 | M_Dissolve (Instance) |
| 네 마리가 쓰는 머티리얼 | 서로 다른 4개 | | |
② 중복 사망 — D에 한 프레임 처치 3번
| 항목 | 값 | 판정 |
|---|---|---|
| D의 onDeath 호출 | 1번 | ✓ |
| 오른 점수 (A · B · D 세 마리) | +30 | ✓ 10 × 3 |
③ 머티리얼을 함께 쓰면? — 측정용 스프라이트 5개 · 첫 번째의 머티리얼에 진행도 0.5
| 방식 | 화면이 바뀐 스프라이트 |
|---|---|
| 다섯이 머티리얼 하나를 함께 씀 (sharedMaterial · 에셋을 직접 바꾼 것과 같다) | 5 / 5 |
| 각자 복사본 (.material — HitReceiver · EnemyAI가 쓰는 방식) | 1 / 5 |
        읽는 법: ① 진행도가 적마다 다르다 — 각자 복사본이라 섞이지 않는다 ② 세 번 맞아도 사망은 한 번 ③ 하나를 함께 쓰면 한 마리 값이 모두에게 간다
        ── 다음 ── 5-2

[측정] #6 풀 장부 — 10마리씩 내보내고 바로 처치 × 6번 (스포너의 Spawn을 직접 부른다 · 최대 50마리)
| 처치 수 | 풀 소속 살아 있는 적 (실제) | 풀이 '사용 중'으로 셈 | 쉬는 적 | 만들어진 적 오브젝트 | 스포너가 새 적을 내보낼까 |
|---|---|---|---|---|---|
| 0 | 33 | 33 | 0 | 33 | 예 |
| 65 | 0 | 0 | 44 | 44 | 예 |
| 97 | 0 | 0 | 44 | 44 | 예 |
| 풀에서 나왔는데 이미 죽어 있던 적 | 0마리 | | | | |
| 판정 | ✓ 장부와 실제가 같고, 적이 계속 나온다 | | | | |
        읽는 법: '사용 중'이 실제 살아 있는 적보다 크면 죽은 적이 장부에 남은 것이다. 최대 50에 닿으면 SpawnLoop가 더는 적을 내보내지 않는다
        ── 다음 ── Stop → 6단계

<table>
  <tr>
    <th width="1200px">사진</th>
  </tr>
  <tr>
    <td align="center"><img src="Assets/CG2Week11/Captures/week11_edge_moves.png" width="800"></td>
  </tr>
  <tr>
    <td align="center"><img src="screenshots/스크린샷 2026-12-16 173923.png" width="800"></td>
  </tr>
</table>
