using UnityEngine;

namespace Dongxi
{
    /// <summary>
    /// 东溪世界构建器：把 HTML 试玩版验证过的场景布局（村口/水塘/溪道/泉石/演武场）
    /// 程序化移植进 Unity。地形公式、水面、植被、建筑全部按验证稿坐标搭建。
    /// </summary>
    public static class DongxiWorldBuilder
    {
        public static Transform Build(Transform parent)
        {
            var root = new GameObject("DongxiWorld").transform;
            root.SetParent(parent, false);
            BuildTerrain(root);
            BuildWater(root);
            BuildVillage(root);
            BuildSpring(root);
            BuildArena(root);
            BuildNature(root);
            BuildLights(root);
            return root;
        }

        // 与 HTML 试玩版完全一致的地形公式
        public static float TerrainHeight(float x, float z)
        {
            float h = Mathf.Sin(x * 0.045f) * Mathf.Cos(z * 0.055f) * 1.6f
                    + Mathf.Sin(x * 0.11f + 2.0f) * 0.5f + Mathf.Cos(z * 0.13f) * 0.45f;
            float m = Mathf.Max(0f, (z - 8f) / 22f);   // 北山
            h += m * m * 18f;
            float m2 = Mathf.Max(0f, (-20f - x) / 24f); // 西山
            h += m2 * m2 * 10f;
            float d = Mathf.Sqrt((x - 9f) * (x - 9f) + (z + 8f) * (z + 8f));
            if (d < 6f) h = Mathf.Min(h, 0.35f * (1f - d / 6f) + 0.15f);
            return h;
        }

        static void BuildTerrain(Transform root)
        {
            var go = new GameObject("Terrain");
            go.transform.SetParent(root, false);
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            var mesh = new Mesh { name = "TerrainMesh" };

            int seg = 110;
            var verts = new Vector3[(seg + 1) * (seg + 1)];
            var colors = new Color[verts.Length];
            int vi = 0;
            for (int z = 0; z <= seg; z++)
            for (int x = 0; x <= seg; x++)
            {
                float wx = (x - seg / 2f) * 2.0f;
                float wz = (z - seg / 2f) * 2.0f;
                float h = TerrainHeight(wx, wz);
                verts[vi] = new Vector3(wx, h, wz);
                colors[vi] = HeightColor(h);
                vi++;
            }
            var tris = new int[seg * seg * 6];
            int ti = 0;
            for (int z = 0; z < seg; z++)
            for (int x = 0; x < seg; x++)
            {
                int a = z * (seg + 1) + x, b = a + 1, c = a + (seg + 1), d = c + 1;
                tris[ti++] = a; tris[ti++] = c; tris[ti++] = b;
                tris[ti++] = b; tris[ti++] = c; tris[ti++] = d;
            }
            mesh.vertices = verts;
            mesh.colors = colors;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mf.sharedMesh = mesh;
            mr.sharedMaterial = Mat(new Color(0.4f, 0.5f, 0.35f), 1f);
        }

        static Color HeightColor(float h)
        {
            if (h > 13f) return Color.Lerp(new Color(0.36f, 0.39f, 0.41f), new Color(0.81f, 0.84f, 0.85f), Mathf.Clamp01((h - 13f) / 10f));
            if (h > 5f) return Color.Lerp(new Color(0.43f, 0.42f, 0.27f), new Color(0.36f, 0.39f, 0.41f), Mathf.Clamp01((h - 5f) / 8f));
            return Color.Lerp(new Color(0.29f, 0.36f, 0.22f), new Color(0.43f, 0.42f, 0.27f), Mathf.Clamp01(h / 5f));
        }

        static void BuildWater(Transform root)
        {
            var pond = MakeDisc(root, "Pond", 6.2f, 56, new Color(0.08f, 0.26f, 0.30f), 0.75f);
            pond.localPosition = new Vector3(-11f, 0.05f, -4f);
            var creekPts = new float[][] {
                new float[] {-11,-4}, new float[] {-8,-3}, new float[] {-5,-2.2f},
                new float[] {-2.5f,-1.5f}, new float[] {0.5f,-0.8f}, new float[] {4,0.2f},
                new float[] {7,1.2f}, new float[] {9,3.5f}, new float[] {9,6.5f}, new float[] {9,8} };
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            float w = 1.6f;
            for (int i = 0; i < creekPts.Length - 1; i++)
            {
                var a = new Vector2(creekPts[i][0], creekPts[i][1]);
                var b = new Vector2(creekPts[i + 1][0], creekPts[i + 1][1]);
                var d = (b - a).normalized;
                var n = new Vector2(-d.y, d.x);
                var p0 = a + n * w, p1 = a - n * w, p2 = b + n * w, p3 = b - n * w;
                int baseI = verts.Count;
                verts.Add(new Vector3(p0.x, 0.06f, p0.y));
                verts.Add(new Vector3(p1.x, 0.06f, p1.y));
                verts.Add(new Vector3(p2.x, 0.06f, p2.y));
                verts.Add(new Vector3(p3.x, 0.06f, p3.y));
                tris.Add(baseI); tris.Add(baseI + 2); tris.Add(baseI + 1);
                tris.Add(baseI); tris.Add(baseI + 3); tris.Add(baseI + 2);
            }
            var cm = new GameObject("Creek").transform; cm.SetParent(root, false);
            var mf = cm.gameObject.AddComponent<MeshFilter>();
            var mr = cm.gameObject.AddComponent<MeshRenderer>();
            var mesh = new Mesh { name = "CreekMesh" };
            mesh.vertices = verts.ToArray();
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mf.sharedMesh = mesh;
            mr.sharedMaterial = Mat(new Color(0.08f, 0.26f, 0.30f), 0.75f);
        }

        static Transform MakeDisc(Transform root, string name, float radius, int seg, Color color, float alpha)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            var mesh = new Mesh { name = name + "Mesh" };
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            verts.Add(Vector3.zero);
            for (int i = 0; i < seg; i++)
            {
                float a1 = i * Mathf.PI * 2 / seg, a2 = (i + 1) * Mathf.PI * 2 / seg;
                verts.Add(new Vector3(Mathf.Cos(a1) * radius, 0, Mathf.Sin(a1) * radius));
                verts.Add(new Vector3(Mathf.Cos(a2) * radius, 0, Mathf.Sin(a2) * radius));
                tris.Add(0); tris.Add(2 * i + 2); tris.Add(2 * i + 1);
            }
            mesh.vertices = verts.ToArray();
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mf.sharedMesh = mesh;
            mr.sharedMaterial = Mat(color, alpha);
            return go.transform;
        }

        static void BuildVillage(Transform root)
        {
            House(root, -7.5f, 3f, 0.35f);
            House(root, 6.5f, 4.8f, -0.55f);
            House(root, -6.5f, -7.5f, 1.15f);
            House(root, -1f, -10.5f, 0.3f);
            House(root, 0.5f, -12.5f, 0f);
            House(root, -12f, 8f, 2.2f, 0.85f);
            Path(root, 0f, 6f, 3.4f, 18f);
            Path(root, 0f, -2.5f, 3.4f, 9f);
            Path(root, 2.6f, -6.5f, 9f, 3.4f);
            Path(root, 6.5f, 1.5f, 3.2f, 6.5f);
            Box(root, "FishingDeck", new Vector3(-11f, 0.4f, -4f), new Vector3(3f, 0.2f, 2.2f), new Color(0.43f, 0.32f, 0.20f));
            for (int i = 0; i < 30; i++)
            {
                float a = Random.value * Mathf.PI * 2, rr = 5.2f + Random.value * 1.6f;
                Reed(root, -11f + Mathf.Cos(a) * rr, -4f + Mathf.Sin(a) * rr);
            }
            Lantern(root, -4.6f, -2.6f);
            Lantern(root, 4.9f, -1.9f);
            Lantern(root, -3.4f, 4.4f);
            Lantern(root, 8.6f, 2.2f);
            Lantern(root, -9.5f, -0.5f);
        }

        static void House(Transform root, float x, float z, float rot, float s = 1f)
        {
            var g = new GameObject("House");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(x, 0, z);
            g.transform.rotation = Quaternion.Euler(0, rot * Mathf.Rad2Deg, 0);
            Wall(g.transform, new Vector3(0, 1.35f * s, 0), new Vector3(4.6f * s, 2.7f * s, 3.8f * s), new Color(0.85f, 0.82f, 0.74f));
            Wall(g.transform, new Vector3(0, 2.84f * s, 0), new Vector3(5.6f * s, 0.28f * s, 4.8f * s), new Color(0.30f, 0.32f, 0.34f));
            Wall(g.transform, new Vector3(0, 3.42f * s, 1.15f * s), new Vector3(5.6f * s, 0.24f * s, 2.6f * s), new Color(0.30f, 0.32f, 0.34f), -36f);
            Wall(g.transform, new Vector3(0, 3.42f * s, -1.15f * s), new Vector3(5.6f * s, 0.24f * s, 2.6f * s), new Color(0.30f, 0.32f, 0.34f), 36f);
            Wall(g.transform, new Vector3(0, 3.72f * s, 0), new Vector3(5.6f * s, 0.18f * s, 0.3f * s), new Color(0.24f, 0.25f, 0.27f));
            Wall(g.transform, new Vector3(0, 0.95f * s, 1.95f * s), new Vector3(1.05f * s, 1.9f * s, 0.12f * s), new Color(0.43f, 0.32f, 0.20f));
        }

        static void Wall(Transform parent, Vector3 pos, Vector3 size, Color color, float pitch = 0f)
        {
            Box(parent, "Wall", pos, size, color, pitch);
        }

        static void Path(Transform root, float x, float z, float w, float d)
        {
            Box(root, "Path", new Vector3(x, 0.04f, z), new Vector3(w, 0.08f, d), new Color(0.55f, 0.52f, 0.47f));
        }

        static void Reed(Transform root, float x, float z)
        {
            var go = new GameObject("Reed");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, 0.6f, z);
            go.transform.rotation = Quaternion.Euler(0, Random.value * 360f, (Random.value - 0.5f) * 20f);
            Box(go.transform, "Stalk", Vector3.zero, new Vector3(0.05f, 1.3f, 0.05f), new Color(0.47f, 0.53f, 0.29f));
        }

        static void Lantern(Transform root, float x, float z)
        {
            var g = new GameObject("Lantern");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(x, 0, z);
            Box(g.transform, "Pole", new Vector3(0, 1.4f, 0), new Vector3(0.12f, 2.8f, 0.12f), new Color(0.43f, 0.32f, 0.20f));
            var lamp = new GameObject("Lamp");
            lamp.transform.SetParent(g.transform, false);
            lamp.transform.localPosition = new Vector3(0, 2.35f, 0);
            var lr = lamp.AddComponent<MeshRenderer>();
            var lmf = lamp.AddComponent<MeshFilter>();
            lmf.sharedMesh = SphereMesh(0.17f);
            lr.sharedMaterial = EmissiveMat(new Color(1f, 0.7f, 0.28f), new Color(1f, 0.55f, 0.17f));
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.61f, 0.31f);
            light.intensity = 1.1f;
            light.range = 13f;
        }

        static void BuildSpring(Transform root)
        {
            var g = new GameObject("SpringStone");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(9f, 0, -8f);
            var stone = new GameObject("Stone");
            stone.transform.SetParent(g.transform, false);
            stone.transform.localPosition = new Vector3(0, 0.55f, 0);
            stone.transform.rotation = Quaternion.Euler(25f, 43f, 8f);
            var sr = stone.AddComponent<MeshRenderer>();
            var smf = stone.AddComponent<MeshFilter>();
            smf.sharedMesh = RockMesh(0.95f);
            sr.sharedMaterial = Mat(new Color(0.42f, 0.44f, 0.45f), 1f);
            MakeDisc(root, "SpringPool", 1.7f, 40, new Color(0.08f, 0.26f, 0.30f), 0.75f).localPosition = new Vector3(9f, 0.05f, -8f);
            for (int i = 0; i < 3; i++)
            {
                var ring = MakeDisc(root, "RuneRing" + i, 1.05f + i * 0.55f, 48, new Color(0.5f, 0.91f, 0.82f), 0.4f - i * 0.1f);
                ring.localPosition = new Vector3(9f, 0.08f - i * 0.01f, -8f);
                ring.localScale = Vector3.one * (1f + i * 0.55f);
                ring.gameObject.AddComponent<RuneRing>().Phase = i;
            }
        }

        static void BuildArena(Transform root)
        {
            MakeDisc(root, "Arena", 4.2f, 40, new Color(0.54f, 0.44f, 0.29f), 1f).localPosition = new Vector3(3f, 0.02f, 5f);
            for (int i = 0; i < 4; i++)
            {
                float a = i / 4f * Mathf.PI * 2;
                Box(root, "Target", new Vector3(3f + Mathf.Cos(a) * 3.4f, 0.58f, 5f + Mathf.Sin(a) * 3.4f),
                    new Vector3(0.3f, 1.15f, 0.12f), new Color(0.43f, 0.32f, 0.20f), -a * Mathf.Rad2Deg);
            }
        }

        static void BuildNature(Transform root)
        {
            for (int i = 0; i < 40; i++)
            {
                float a = Random.value * Mathf.PI * 2, r = 16f + Random.value * 34f;
                Tree(root, Mathf.Cos(a) * r, Mathf.Sin(a) * r - 4f, 0.7f + Random.value * 0.8f);
            }
            for (int i = 0; i < 26; i++)
                Pine(root, -46f + Random.value * 16f, -30f + Random.value * 10f, 0.9f + Random.value * 0.6f);
            for (int i = 0; i < 30; i++)
                Pine(root, 20f + Random.value * 30f, -36f + Random.value * 12f, 1f + Random.value);
            for (int i = 0; i < 30; i++)
                Bamboo(root, -15f + Random.value * 4f, -13f + Random.value * 7f);
            for (int i = 0; i < 22; i++)
                Rock(root, -30f + Random.value * 60f, -44f + Random.value * 30f, 0.6f + Random.value * 1.4f);
        }

        static void Tree(Transform root, float x, float z, float s)
        {
            var g = new GameObject("Tree");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(x, 0, z);
            Box(g.transform, "Trunk", new Vector3(0, 1.1f * s, 0), new Vector3(0.28f * s, 2.2f * s, 0.28f * s), new Color(0.37f, 0.27f, 0.18f));
            Blob(g.transform, "Leaf", new Vector3(0, 2.7f * s, 0), 0.95f * s, new Color(0.25f, 0.35f, 0.20f));
            Blob(g.transform, "Leaf2", new Vector3(0.45f * s, 2.35f * s, 0), 0.55f * s, new Color(0.25f, 0.35f, 0.20f));
            Blob(g.transform, "Leaf3", new Vector3(-0.4f * s, 2.45f * s, 0), 0.5f * s, new Color(0.25f, 0.35f, 0.20f));
        }

        static void Pine(Transform root, float x, float z, float s)
        {
            var g = new GameObject("Pine");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(x, 0, z);
            Box(g.transform, "Trunk", new Vector3(0, 0.8f * s, 0), new Vector3(0.32f * s, 1.6f * s, 0.32f * s), new Color(0.30f, 0.23f, 0.16f));
            for (int i = 0; i < 4; i++)
                Cone(g.transform, "Crown" + i, new Vector3(0, (1.3f + i * 0.6f) * s, 0),
                    (1.05f - i * 0.2f) * s, (1.1f + i * 0.15f) * s, new Color(0.22f, 0.31f, 0.23f));
        }

        static void Bamboo(Transform root, float x, float z)
        {
            var g = new GameObject("Bamboo");
            g.transform.SetParent(root, false);
            float h = 3.2f + Random.value * 1.6f;
            g.transform.position = new Vector3(x, 0, z);
            Box(g.transform, "Stalk", new Vector3(0, h / 2f, 0), new Vector3(0.14f, h, 0.14f), new Color(0.31f, 0.42f, 0.23f));
        }

        static void Rock(Transform root, float x, float z, float s)
        {
            var g = new GameObject("Rock");
            g.transform.SetParent(root, false);
            g.transform.position = new Vector3(x, 0.3f * s, z);
            g.transform.rotation = Random.rotation;
            var mr = g.AddComponent<MeshRenderer>();
            var mf = g.AddComponent<MeshFilter>();
            mf.sharedMesh = RockMesh(0.5f * s);
            mr.sharedMaterial = Mat(new Color(0.42f, 0.44f, 0.45f), 1f);
        }

        static void Blob(Transform parent, string name, Vector3 pos, float r, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var mr = go.AddComponent<MeshRenderer>();
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = SphereMesh(r);
            mr.sharedMaterial = Mat(color, 1f);
        }

        static void Cone(Transform parent, string name, Vector3 pos, float r, float h, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var mr = go.AddComponent<MeshRenderer>();
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = ConeMesh(r, h);
            mr.sharedMaterial = Mat(color, 1f);
        }

        static void Box(Transform parent, string name, Vector3 pos, Vector3 size, Color color, float pitch = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.rotation = pitch == 0f ? Quaternion.identity : Quaternion.Euler(pitch, 0, 0);
            var mr = go.AddComponent<MeshRenderer>();
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = BoxMesh(size);
            mr.sharedMaterial = Mat(color, 1f);
        }

        static void BuildLights(Transform root)
        {
            var hemi = new GameObject("SkyLight");
            hemi.transform.SetParent(root, false);
            var hl = hemi.AddComponent<Light>();
            hl.type = LightType.Directional;
            hl.color = new Color(0.66f, 0.77f, 0.85f);
            hl.intensity = 0.9f;
            hemi.transform.rotation = Quaternion.Euler(45f, 30f, 20f);
            var sun = new GameObject("Sun");
            sun.transform.SetParent(root, false);
            var sl = sun.AddComponent<Light>();
            sl.type = LightType.Directional;
            sl.color = new Color(1f, 0.76f, 0.48f);
            sl.intensity = 1.6f;
            sl.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, 35f, 20f);
        }

        public static Mesh BoxMesh(Vector3 size)
        {
            var m = new Mesh { name = "Box" };
            m.vertices = new Vector3[] {
                new Vector3(-size.x/2,-size.y/2,-size.z/2), new Vector3(size.x/2,-size.y/2,-size.z/2),
                new Vector3(size.x/2, size.y/2,-size.z/2), new Vector3(-size.x/2, size.y/2,-size.z/2),
                new Vector3(-size.x/2,-size.y/2, size.z/2), new Vector3(size.x/2,-size.y/2, size.z/2),
                new Vector3(size.x/2, size.y/2, size.z/2), new Vector3(-size.x/2, size.y/2, size.z/2) };
            m.triangles = new int[] {
                0,2,1, 0,3,2, 4,5,6, 4,6,7,
                0,1,5, 0,5,4, 3,6,2, 3,7,6,
                1,2,6, 1,6,5, 0,4,7, 0,7,3 };
            m.RecalculateNormals();
            return m;
        }

        public static Mesh SphereMesh(float r)
        {
            int seg = 14;
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            for (int y = 0; y <= seg; y++)
            for (int x = 0; x <= seg; x++)
            {
                float a = x / (float)seg * Mathf.PI * 2;
                float b = y / (float)seg * Mathf.PI;
                verts.Add(new Vector3(
                    Mathf.Sin(b) * Mathf.Cos(a) * r,
                    Mathf.Cos(b) * r,
                    Mathf.Sin(b) * Mathf.Sin(a) * r));
            }
            for (int y = 0; y < seg; y++)
            for (int x = 0; x < seg; x++)
            {
                int a = y * (seg + 1) + x, b = a + 1, c = a + (seg + 1), d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var m = new Mesh { name = "Sphere" };
            m.vertices = verts.ToArray();
            m.triangles = tris.ToArray();
            m.RecalculateNormals();
            return m;
        }

        static Mesh ConeMesh(float r, float h)
        {
            int seg = 8;
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            verts.Add(new Vector3(0, h / 2f, 0));
            verts.Add(new Vector3(0, -h / 2f, 0));
            for (int i = 0; i < seg; i++)
                verts.Add(new Vector3(Mathf.Cos(i * Mathf.PI * 2 / seg) * r, -h / 2f, Mathf.Sin(i * Mathf.PI * 2 / seg) * r));
            for (int i = 0; i < seg; i++)
            {
                int a = 2 + i, b = 2 + (i + 1) % seg;
                tris.Add(0); tris.Add(b); tris.Add(a);
                tris.Add(1); tris.Add(a); tris.Add(b);
            }
            var m = new Mesh { name = "Cone" };
            m.vertices = verts.ToArray();
            m.triangles = tris.ToArray();
            m.RecalculateNormals();
            return m;
        }

        static Mesh RockMesh(float s)
        {
            var m = new Mesh { name = "Rock" };
            m.vertices = new Vector3[] {
                new Vector3(-0.5f*s, 0.2f*s, 0.3f*s), new Vector3(0.5f*s, 0.3f*s, 0.4f*s),
                new Vector3(0.4f*s, 0.6f*s, -0.3f*s), new Vector3(-0.4f*s, 0.5f*s, -0.4f*s) };
            m.triangles = new int[] { 0,1,2, 0,2,3, 0,3,1, 3,2,1, 1,2,0, 3,0,2 };
            m.RecalculateNormals();
            return m;
        }

        static Material Mat(Color c, float alpha)
        {
            var sh = Shader.Find("Standard");
            var m = new Material(sh) { color = c };
            if (alpha < 1f)
            {
                m.SetFloat("_Mode", 3);
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.DisableKeyword("_ALPHATEST_ON");
                m.EnableKeyword("_ALPHABLEND_ON");
                m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                m.renderQueue = 3000;
            }
            return m;
        }

        static Material EmissiveMat(Color baseCol, Color emissive)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = baseCol;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emissive * 1.5f);
            return m;
        }
    }

    /// <summary>泉石涟漪脉动环。</summary>
    public class RuneRing : MonoBehaviour
    {
        public float Phase;
        void Update()
        {
            var mat = GetComponent<MeshRenderer>().sharedMaterial;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 2.2f + Phase * 2f);
            mat.color = new Color(0.5f, 0.91f, 0.82f, Mathf.Lerp(0.15f, 0.55f, pulse));
            transform.localScale = Vector3.one * (1f + Phase * 0.55f) * (1f + pulse * 0.06f);
        }
    }
}
