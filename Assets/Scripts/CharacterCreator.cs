using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

namespace Dongxi
{
    /// <summary>
    /// 创角界面：性别切换（女主松绡行者 / 男主松青行者）、面容预设、捏脸滑条（BlendShape）。
    /// 确认后生成角色并进入游戏；外观存档到 PlayerPrefs。
    /// </summary>
    public class CharacterCreator : MonoBehaviour
    {
        [Header("角色预制体")]
        public GameObject heroinePrefab;   // 女主
        public GameObject heroPrefab;     // 男主

        [Header("脸型 BlendShape 名称（与 Blender 导出一致）")]
        public string[] faceKeys = { "FaceWide", "FaceNarrow", "EyeBig", "NoseHigh", "MouthWide", "JawWide", "CheekFull" };
        public string[] faceLabels = { "脸型宽", "脸型窄", "眼睛大", "鼻梁高", "嘴宽", "下颌宽", "脸颊饱满" };

        string gender = "female";
        float[] weights = new float[7];
        bool confirmed;

        GUIStyle titleStyle, boxStyle, buttonStyle, toggleStyle, sliderStyle, labelStyle;

        void Start()
        {
            LoadSaved();
            BuildStyles();
        }

        void LoadSaved()
        {
            gender = PlayerPrefs.GetString("dx_gender", "female");
            for (int i = 0; i < 7; i++)
                weights[i] = PlayerPrefs.GetFloat("dx_face_" + i, 0f);
        }

        void Save()
        {
            PlayerPrefs.SetString("dx_gender", gender);
            for (int i = 0; i < 7; i++)
                PlayerPrefs.SetFloat("dx_face_" + i, weights[i]);
            PlayerPrefs.Save();
        }

        void BuildStyles()
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.95f, 0.9f, 0.75f) } };
            boxStyle = new GUIStyle(GUI.skin.box) { normal = { background = MakeTex(new Color(0.13f, 0.16f, 0.19f, 0.92f)) } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 15 };
            toggleStyle = new GUIStyle(GUI.skin.toggle) { fontSize = 15 };
            sliderStyle = new GUIStyle(GUI.skin.horizontalSlider);
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.85f, 0.82f, 0.7f) } };
        }

        Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(32, 32);
            var px = new Color[32 * 32];
            for (int i = 0; i < px.Length; i++) px[i] = c;
            t.SetPixels(px); t.Apply();
            return t;
        }

        void OnGUI()
        {
            if (confirmed) return;

            var area = new Rect(0, 0, 460, 520);
            area.center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            GUI.Box(area, "", boxStyle);
            GUI.Label(new Rect(area.x, area.y + 12, area.width, 36), "东溪 · 创角", titleStyle);

            // 性别
            GUI.Label(new Rect(area.x + 30, area.y + 60, 60, 28), "性别", labelStyle);
            femaleToggle = GUI.Toggle(new Rect(area.x + 95, area.y + 58, 130, 30), gender == "female", "女主 · 松绡行者", toggleStyle);
            maleToggle = GUI.Toggle(new Rect(area.x + 240, area.y + 58, 130, 30), gender == "male", "男主 · 松青行者", toggleStyle);
            if (femaleToggle && gender != "female") { gender = "female"; }
            if (maleToggle && gender != "male") { gender = "male"; }

            // 预设
            GUI.Label(new Rect(area.x + 30, area.y + 100, 200, 24), "面容预设", labelStyle);
            if (GUI.Button(new Rect(area.x + 30, area.y + 126, 120, 30), "清瘦瓜子脸")) SetPreset(0);
            if (GUI.Button(new Rect(area.x + 160, area.y + 126, 120, 30), "圆润福相脸")) SetPreset(1);
            if (GUI.Button(new Rect(area.x + 290, area.y + 126, 120, 30), "默认素颜")) SetPreset(2);

            // 捏脸滑条
            GUI.Label(new Rect(area.x + 30, area.y + 170, 200, 24), "捏脸（脸型/眼/鼻/嘴）", labelStyle);
            for (int i = 0; i < faceKeys.Length; i++)
            {
                float y = area.y + 198 + i * 27;
                GUI.Label(new Rect(area.x + 30, y, 80, 24), faceLabels[i], labelStyle);
                weights[i] = GUI.HorizontalSlider(new Rect(area.x + 115, y, 240, 24), weights[i], 0f, 1f, sliderStyle);
                GUI.Label(new Rect(area.x + 362, y, 50, 24), Mathf.RoundToInt(weights[i] * 100) + "%", labelStyle);
            }

            // 确认
            if (GUI.Button(new Rect(area.x + 30, area.y + 452, 180, 44), "确认创角 · 入村", buttonStyle))
            {
                Save();
                Confirm();
            }
            if (GUI.Button(new Rect(area.x + 250, area.y + 452, 180, 44), "随机面容", buttonStyle))
            {
                for (int i = 0; i < 7; i++) weights[i] = Random.value;
                Save();
            }
        }

        bool femaleToggle, maleToggle;

        void SetPreset(int id)
        {
            switch (id)
            {
                case 0: weights = new float[] { 0.15f, 0.55f, 0.35f, 0.30f, 0.25f, 0.30f, 0.20f }; break;
                case 1: weights = new float[] { 0.55f, 0.10f, 0.60f, 0.45f, 0.55f, 0.50f, 0.65f }; break;
                default: weights = new float[7]; break;
            }
            Save();
        }

        /// <summary>确认创角：按性别生成角色并进入游戏。</summary>
        public void Confirm()
        {
            confirmed = true;
            if (NetworkManager.Singleton == null)
            {
                var nmGo = new GameObject("NetworkManager");
                nmGo.AddComponent<NetworkManager>();
            }
            var prefab = gender == "male" ? heroPrefab : heroinePrefab;
            if (prefab == null)
            {
                prefab = Resources.Load<GameObject>("Characters/" + (gender == "male" ? "男主_松青行者" : "松绡行者_v3"));
            }
            if (prefab == null) { Debug.LogError("找不到角色预制体"); return; }

            // 运行时补 NGO 组件（防重复）
            if (prefab.GetComponent<NetworkObject>() == null) prefab.AddComponent<NetworkObject>();
            if (prefab.GetComponent<NetworkTransform>() == null) prefab.AddComponent<NetworkTransform>();
            if (prefab.GetComponent<HeroineController>() == null) prefab.AddComponent<HeroineController>();
            NetworkManager.Singleton.NetworkConfig.PlayerPrefab = prefab;

            // 应用脸型到预制体 SkinnedMeshRenderer
            ApplyFaceToPrefab(prefab);

            // 启动主机
            NetworkManager.Singleton.StartHost();
            gameObject.SetActive(false);
        }

        void ApplyFaceToPrefab(GameObject prefab)
        {
            var smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null) return;
            for (int i = 0; i < faceKeys.Length; i++)
            {
                int idx = smr.sharedMesh.GetBlendShapeIndex(faceKeys[i]);
                if (idx >= 0) smr.SetBlendShapeWeight(idx, weights[i] * 100f);
            }
        }
    }
}
