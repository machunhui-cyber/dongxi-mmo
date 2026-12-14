using UnityEngine;
using Unity.Netcode;

namespace Dongxi
{
    /// <summary>
    /// 启动器：挂在场景空物体上。
    /// Awake：构建东溪世界 + 加载女主预制体 + 创建 NetworkManager（NGO）
    /// F1 = 主机（自己当服务器+玩家） F2 = 客户端加入（127.0.0.1:7777）
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public GameObject heroinePrefab;

        void Awake()
        {
            // 世界（地形/水/村/泉/演武场/植被/灯光）
            DongxiWorldBuilder.Build(transform);

            // 女主预制体：从 Resources 加载带骨骼的 FBX
            if (heroinePrefab == null)
                heroinePrefab = Resources.Load<GameObject>("Characters/松绡行者_v3");
            if (heroinePrefab == null)
            {
                Debug.LogError("找不到女主资源 Characters/松绡行者_v3");
                return;
            }

            // 运行时补 NGO 组件（预制体来自 FBX，不带网络组件）
            heroinePrefab.AddComponent<NetworkObject>();
            heroinePrefab.AddComponent<NetworkTransform>();
            heroinePrefab.AddComponent<HeroineController>();
            // CharacterController 由 HeroineController 的 RequireComponent 自动补齐

            // NetworkManager（代码创建，无需场景物体）
            if (NetworkManager.Singleton == null)
            {
                var nmGo = new GameObject("NetworkManager");
                nmGo.AddComponent<NetworkManager>();
            }
            NetworkManager.Singleton.NetworkConfig.PlayerPrefab = heroinePrefab;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient) return;
                NetworkManager.Singleton.StartHost();
                Debug.Log("已启动主机（东溪世界开启）");
            }
            if (Input.GetKeyDown(KeyCode.F2))
            {
                if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient) return;
                NetworkManager.Singleton.StartClient();
                Debug.Log("已作为客户端加入");
            }
        }
    }
}
