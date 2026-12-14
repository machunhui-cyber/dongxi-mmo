using UnityEngine;
using System.Collections.Generic;

namespace Dongxi
{
    /// <summary>
    /// 女主控制器：CharacterController 移动 + 骨骼动画驱动。
    /// 移植自 HTML 试玩版验证过的手感参数（速度/跳跃/状态机）。
    /// 联机：本地玩家操控，NetworkTransform 同步根节点。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class HeroineController : NetworkBehaviour
    {
        [Header("移动参数（与试玩版一致）")]
        public float walkSpeed = 4.2f;
        public float runSpeed = 7.5f;
        public float jumpSpeed = 4.2f;
        public float gravity = 12f;

        [Header("骨骼引用（自动按名字查找）")]
        public Transform rootBone, pelvis, spine, chest, neck, head;
        public Transform shoulderL, shoulderR, upperArmL, upperArmR, lowerArmL, lowerArmR, handL, handR;
        public Transform hipL, hipR, kneeL, kneeR, footL, footR;

        CharacterController cc;
        HeroineAnimator animator;
        Vector3 velocity;
        bool prevSpace, grounded = true;
        bool meditating;

        public override void OnNetworkSpawn()
        {
            cc = GetComponent<CharacterController>();
            animator = new HeroineAnimator();

            if (IsOwner)
            {
                FindBones(transform);
                animator.SetReferences(rootBone, head, shoulderL, shoulderR,
                    lowerArmL, lowerArmR, hipL, hipR, kneeL, kneeR);
                transform.position = new Vector3(0f, DongxiWorldBuilder.TerrainHeight(0f, 2f), 2f);
                var cam = Camera.main;
                if (cam != null) cam.GetComponent<CameraFollow>().Target = transform;
            }
        }

        void FindBones(Transform t)
        {
            var all = new List<Transform>();
            t.GetComponentsInChildren(true, all);
            foreach (var b in all)
            {
                switch (b.name)
                {
                    case "Root": rootBone = b; break;
                    case "Pelvis": pelvis = b; break;
                    case "Spine": spine = b; break;
                    case "Chest": chest = b; break;
                    case "Neck": neck = b; break;
                    case "Head": head = b; break;
                    case "ShoulderL": shoulderL = b; break;
                    case "ShoulderR": shoulderR = b; break;
                    case "UpperArmL": upperArmL = b; break;
                    case "UpperArmR": upperArmR = b; break;
                    case "LowerArmL": lowerArmL = b; break;
                    case "LowerArmR": lowerArmR = b; break;
                    case "HandL": handL = b; break;
                    case "HandR": handR = b; break;
                    case "HipL": hipL = b; break;
                    case "HipR": hipR = b; break;
                    case "KneeL": kneeL = b; break;
                    case "KneeR": kneeR = b; break;
                    case "FootL": footL = b; break;
                    case "FootR": footR = b; break;
                }
            }
        }

        void Update()
        {
            if (!IsOwner) return;
            float dt = Time.deltaTime;

            float mx = 0, mz = 0;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) mz -= 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) mz += 1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) mx -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) mx += 1;
            bool running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool moving = mx != 0 || mz != 0;
            float speed = running ? runSpeed : walkSpeed;

            // 跳跃（沿触发 + 高度钳制）
            float groundY = DongxiWorldBuilder.TerrainHeight(transform.position.x, transform.position.z);
            bool space = Input.GetKey(KeyCode.Space);
            if (space && !prevSpace && grounded && !meditating && transform.position.y <= groundY + 0.05f)
                velocity.y = jumpSpeed;
            prevSpace = space;
            velocity.y -= gravity * dt;

            // 统一走 CharacterController.Move（水平 + 垂直一次完成，避免双重重力）
            float dxTotal = 0, dzTotal = 0;
            if (moving && !meditating)
            {
                var cf = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
                float yaw = cf != null ? cf.Yaw : Mathf.PI;
                float sin = Mathf.Sin(yaw), cos = Mathf.Cos(yaw);
                dxTotal = mx * cos - mz * sin;
                dzTotal = mx * sin + mz * cos;
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(new Vector3(dxTotal, 0, dzTotal)), 12f * dt);
            }
            Vector3 motion = new Vector3(dxTotal * speed * dt, velocity.y * dt, dzTotal * speed * dt);
            cc.Move(motion);

            Vector3 p = transform.position;
            if (p.y <= groundY) { p.y = groundY; velocity.y = 0; grounded = true; }
            else grounded = false;
            if (p.y > groundY + 5f) { p.y = groundY + 5f; velocity.y = Mathf.Min(velocity.y, 0); }
            transform.position = p;

            // 打坐：靠近泉石按 E
            float dStone = Mathf.Sqrt((p.x - 9f) * (p.x - 9f) + (p.z + 8f) * (p.z + 8f));
            if (Input.GetKeyDown(KeyCode.E) && dStone < 3.4f && !meditating) meditating = true;
            if (meditating && (moving || Input.GetKey(KeyCode.Space))) meditating = false;

            // 状态机
            string state = meditating ? "meditate"
                : (!grounded ? "air"
                : moving ? (running ? "run" : "walk") : "idle");
            animator.SetState(state, dt, moving, running);

            var cam = Camera.main;
            if (cam != null) cam.GetComponent<CameraFollow>().UpdateFollow(transform, dt);
        }
    }
}
