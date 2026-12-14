using UnityEngine;

namespace Dongxi
{
    /// <summary>
    /// 骨骼动画驱动：待机/走路/跑步/跳跃/打坐。
    /// 参数与 HTML 试玩版完全一致（摆动幅度/频率/屈膝角），驱动 Blender 骨架。
    /// </summary>
    public class HeroineAnimator
    {
        Transform rootBone, head;
        Transform shoulderL, shoulderR, lowerArmL, lowerArmR;
        Transform hipL, hipR, kneeL, kneeR;

        float phase;
        float tGlobal;

        public HeroineAnimator() { }

        public void SetReferences(Transform root, Transform headB, Transform shL, Transform shR,
            Transform laL, Transform laR, Transform hlL, Transform hlR, Transform klL, Transform klR)
        {
            rootBone = root; head = headB;
            shoulderL = shL; shoulderR = shR; lowerArmL = laL; lowerArmR = laR;
            hipL = hlL; hipR = hlR; kneeL = klL; kneeR = klR;
        }

        public void SetState(string state, float dt, bool moving, bool running)
        {
            tGlobal += dt;

            // 复位
            if (rootBone != null) rootBone.localRotation = Quaternion.identity;
            if (head != null) head.localRotation = Quaternion.identity;
            if (shoulderL != null) shoulderL.localRotation = Quaternion.identity;
            if (shoulderR != null) shoulderR.localRotation = Quaternion.identity;
            if (lowerArmL != null) lowerArmL.localRotation = Quaternion.identity;
            if (lowerArmR != null) lowerArmR.localRotation = Quaternion.identity;
            if (hipL != null) hipL.localRotation = Quaternion.identity;
            if (hipR != null) hipR.localRotation = Quaternion.identity;
            if (kneeL != null) kneeL.localRotation = Quaternion.identity;
            if (kneeR != null) kneeR.localRotation = Quaternion.identity;
            if (rootBone != null) rootBone.localPosition = Vector3.zero;

            if (state == "idle")
            {
                // 呼吸起伏 + 重心微移
                if (rootBone != null)
                {
                    rootBone.localPosition = new Vector3(0, Mathf.Sin(tGlobal * 1.6f) * 0.012f, 0);
                }
                if (head != null)
                    head.localRotation = Quaternion.Euler(Mathf.Sin(tGlobal * 0.8f) * 3f, 0, 0);
                if (shoulderL != null) shoulderL.localRotation = Quaternion.Euler(4f + Mathf.Sin(tGlobal * 1.6f) * 2f, 0, 0);
                if (shoulderR != null) shoulderR.localRotation = Quaternion.Euler(-4f - Mathf.Sin(tGlobal * 1.6f) * 2f, 0, 0);
            }
            else if (state == "walk" || state == "run")
            {
                float freq = state == "run" ? 13f : 8f;
                phase += dt * freq;
                float sw = Mathf.Sin(phase), sw2 = Mathf.Sin(phase + Mathf.PI);
                float amp = state == "run" ? 0.85f : 0.55f;
                float kneeAmp = state == "run" ? 1.15f : 0.8f;

                if (hipL != null) hipL.localRotation = Quaternion.Euler(sw * amp * Mathf.Rad2Deg, 0, 0);
                if (hipR != null) hipR.localRotation = Quaternion.Euler(sw2 * amp * Mathf.Rad2Deg, 0, 0);
                if (kneeL != null) kneeL.localRotation = Quaternion.Euler((0.12f + Mathf.Max(0, Mathf.Sin(phase + 1f)) * kneeAmp) * Mathf.Rad2Deg, 0, 0);
                if (kneeR != null) kneeR.localRotation = Quaternion.Euler((0.12f + Mathf.Max(0, Mathf.Sin(phase + Mathf.PI + 1f)) * kneeAmp) * Mathf.Rad2Deg, 0, 0);

                if (shoulderL != null) shoulderL.localRotation = Quaternion.Euler(sw2 * (state == "run" ? 0.75f : 0.45f) * Mathf.Rad2Deg, 0, 0);
                if (shoulderR != null) shoulderR.localRotation = Quaternion.Euler(sw * (state == "run" ? 0.75f : 0.45f) * Mathf.Rad2Deg, 0, 0);
                if (lowerArmL != null) lowerArmL.localRotation = Quaternion.Euler((14f + Mathf.Max(0, sw2) * 17f), 0, 0);
                if (lowerArmR != null) lowerArmR.localRotation = Quaternion.Euler((14f + Mathf.Max(0, sw) * 17f), 0, 0);

                if (rootBone != null)
                {
                    float bob = Mathf.Abs(Mathf.Sin(phase)) * (state == "run" ? 0.09f : 0.05f);
                    rootBone.localPosition = new Vector3(0, bob, 0);
                    rootBone.localRotation = Quaternion.Euler((state == "run" ? 8f : 3f), 0, 0);
                }
                if (head != null) head.localRotation = Quaternion.Euler((state == "run" ? -4.5f : -1.7f), 0, 0);
            }
            else if (state == "air")
            {
                // 空中收腿张臂
                if (hipL != null) hipL.localRotation = Quaternion.Euler(-26f, 0, 0);
                if (hipR != null) hipR.localRotation = Quaternion.Euler(-20f, 0, 0);
                if (kneeL != null) kneeL.localRotation = Quaternion.Euler(51f, 0, 0);
                if (kneeR != null) kneeR.localRotation = Quaternion.Euler(40f, 0, 0);
                if (shoulderL != null) shoulderL.localRotation = Quaternion.Euler(-137f, 0, 0);
                if (shoulderR != null) shoulderR.localRotation = Quaternion.Euler(-126f, 0, 0);
                if (rootBone != null) rootBone.localRotation = Quaternion.Euler(-3f, 0, 0);
            }
            else if (state == "meditate")
            {
                // 盘坐：髋前抬、膝折叠、手置膝上
                if (rootBone != null)
                    rootBone.localPosition = new Vector3(0, -0.52f + Mathf.Sin(tGlobal * 1.2f) * 0.012f, 0);
                if (hipL != null) hipL.localRotation = Quaternion.Euler(83f, 0, 0);
                if (hipR != null) hipR.localRotation = Quaternion.Euler(83f, 0, 0);
                if (kneeL != null) kneeL.localRotation = Quaternion.Euler(109f, 0, 0);
                if (kneeR != null) kneeR.localRotation = Quaternion.Euler(109f, 0, 0);
                if (shoulderL != null) shoulderL.localRotation = Quaternion.Euler(112f, 0, 0);
                if (shoulderR != null) shoulderR.localRotation = Quaternion.Euler(112f, 0, 0);
                if (lowerArmL != null) lowerArmL.localRotation = Quaternion.Euler(29f, 0, 0);
                if (lowerArmR != null) lowerArmR.localRotation = Quaternion.Euler(29f, 0, 0);
                if (head != null) head.localRotation = Quaternion.Euler(-7f, 0, 0);
                if (rootBone != null) rootBone.localRotation = Quaternion.Euler(2.3f, 0, 0);
            }
        }
    }
}
