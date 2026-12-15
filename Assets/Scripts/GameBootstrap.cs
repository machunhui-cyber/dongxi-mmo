using UnityEngine;
using Unity.Netcode;

namespace Dongxi
{
    /// <summary>
    /// 启动器：构建东溪世界 + 创建创角界面。
    /// F1 = 打开创角（选性别/捏脸/确认 → 进入游戏）
    /// F2 = 作为客户端直接加入（127.0.0.1:7777）
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public GameObject heroinePrefab;
        public GameObject heroPrefab;

        CharacterCreator creator;

        void Awake()
        {
            // 世界（地形/水/村/泉/演武场/植被/灯光）
            DongxiWorldBuilder.Build(transform);

            // 创角界面（默认隐藏，F1 打开）
            var creatorGo = new GameObject("CharacterCreator");
            creator = creatorGo.AddComponent<CharacterCreator>();
            creator.heroinePrefab = heroinePrefab;
            creator.heroPrefab = heroPrefab;
            creatorGo.SetActive(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient) return;
                FindObjectOfType<CharacterCreator>().gameObject.SetActive(true);
            }
            if (Input.GetKeyDown(KeyCode.F2))
            {
                if (NetworkManager.Singleton == null)
                {
                    var nmGo = new GameObject("NetworkManager");
                    nmGo.AddComponent<NetworkManager>();
                }
                if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient) return;
                NetworkManager.Singleton.NetworkConfig.PlayerPrefab =
                    Resources.Load<GameObject>("Characters/松绡行者_v3");
                NetworkManager.Singleton.StartClient();
                Debug.Log("已作为客户端加入");
            }
        }
    }
}
