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
