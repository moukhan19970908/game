using UnityEngine;
using PaoPao.UI;

namespace PaoPao.Core
{
    /// <summary>
    /// Reads LevelStarter.PendingLevel when Game scene loads and starts the level.
    /// Attach this to a persistent GameObject in Game.unity.
    /// </summary>
    public class GameSceneBootstrap : MonoBehaviour
    {
        void Start()
        {
            var gm = GameManager.Instance;
            if (gm != null)
                gm.StartLevel(LevelStarter.PendingLevel);
        }
    }
}
