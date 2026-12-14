using UnityEngine;

namespace Dongxi
{
    /// <summary>
    /// 第三人称跟随相机：鼠标左键拖动旋转，滚轮缩放。
    /// Yaw 暴露给角色控制器做移动方向换算。
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform Target { get; set; }
        public float Yaw { get; private set; } = Mathf.PI;
        public float Distance { get; private set; } = 6.5f;

        Camera cam;
        bool dragging;
        Vector3 lastMouse;

        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0)) { dragging = true; lastMouse = Input.mousePosition; }
            if (Input.GetMouseButtonUp(0)) dragging = false;
            if (dragging)
            {
                Yaw -= (Input.mousePosition.x - lastMouse.x) * 0.005f;
                Distance = Mathf.Clamp(Distance + (Input.mousePosition.y - lastMouse.y) * 0.01f, 3f, 16f);
                lastMouse = Input.mousePosition;
            }
            if (Input.mouseScrollDelta.y != 0)
                Distance = Mathf.Clamp(Distance - Input.mouseScrollDelta.y * 0.4f, 3f, 16f);
        }

        public void UpdateFollow(Transform hero, float dt)
        {
            if (Target == null) return;
            float cx = hero.position.x + Mathf.Sin(Yaw) * Distance;
            float cz = hero.position.z + Mathf.Cos(Yaw) * Distance;
            float cy = Mathf.Max(DongxiWorldBuilder.TerrainHeight(cx, cz) + 2.2f, hero.position.y + 3.2f);
            Vector3 desired = new Vector3(cx, cy, cz);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Pow(0.001f, dt));
            cam.transform.LookAt(hero.position.x, hero.position.y + 1.2f, hero.position.z);
        }
    }
}
