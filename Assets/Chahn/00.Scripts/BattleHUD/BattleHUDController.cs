using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace Chahn._00.Scripts.BattleHUD
{
    /// <summary>
    /// 전투 씬이 시작된 뒤 플레이어와 보스의 HealthModule을 HUD에 연결한다.
    /// PlaySystem 프리팹으로 옮겨도 씬 오브젝트 참조가 끊기지 않도록 한 번만 탐색한다.
    /// </summary>
    public sealed class BattleHUDController : MonoBehaviour
    {
        [SerializeField] private HealthBarUI playerHealthBar;
        [SerializeField] private HealthBarUI bossHealthBar;

        private IEnumerator Start()
        {
            // 보스의 Start/Initialize가 끝난 다음 MaxHp를 읽기 위해 한 프레임 기다린다.
            yield return null;

            Player player = FindFirstObjectByType<Player>();
            playerHealthBar?.Bind(player);

            // 보스가 컷신 이후에 활성화되는 씬도 있으므로 발견될 때까지 기다린다.
            AbstractBoss boss = null;
            while (boss == null)
            {
                boss = FindFirstObjectByType<AbstractBoss>();

                if (boss == null)
                    yield return null;
            }

            // 보스 Initialize가 실제로 끝나 MaxHp가 준비될 때까지 기다린다.
            while (boss.healthMd == null || boss.healthMd.MaxHp <= 0f)
                yield return null;

            bossHealthBar?.Bind(boss.healthMd);
        }
    }
}
