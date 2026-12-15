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
