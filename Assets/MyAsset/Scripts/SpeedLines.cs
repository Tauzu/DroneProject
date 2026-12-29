using UnityEngine;

/// <summary>
/// 加速して速く飛んでいる間、風の線をカメラの周りに流してスピード感を出す。カメラ自体は揺らさない。
/// 線は進む向きに平行で、機体が見える中央は空けておく。
/// 全部の線を1つのメッシュにまとめるため、描画命令は1回だけ。加速していない間は描画も計算もしない。
/// PlayerCamera.cs の Start から追加される。
/// </summary>
public class SpeedLines : MonoBehaviour
{
    const int Count = 26;               //線の本数
    const float MinRadius = 2.2f;       //カメラを通る進行方向の軸から、線までの距離
    const float MaxRadius = 7f;
    const float Front = 26f;            //線が現れる位置（カメラから前へ）
    const float Back = -4f;             //線が消える位置
    const float MinLength = 1.5f;
    const float MaxLength = 3.5f;
    const float HalfWidth = 0.012f;
    const float FlowScale = 1.5f;       //機体の速さに対する、線の流れる速さ
    const float MaxAlpha = 0.5f;        //最も濃いときの不透明度

    PlayerCamera playerCamera;
    Rigidbody playerBody;
    MeshRenderer lineRenderer;
    Mesh mesh;

    readonly Vector3[] vertices = new Vector3[Count * 4];
    readonly Color32[] colors = new Color32[Count * 4];
    readonly float[] angles = new float[Count];
    readonly float[] radii = new float[Count];
    readonly float[] lengths = new float[Count];
    readonly float[] depths = new float[Count];     //カメラから見た、進行方向の位置
    Vector3 flow = Vector3.forward;     //進む向き（急な向きの変化はなめらかにする）

    void Start()
    {
        playerCamera = this.GetComponent<PlayerCamera>();
        playerBody = playerCamera.playerObj.GetComponent<Rigidbody>();

        int[] triangles = new int[Count * 6];
        for (int i = 0; i < Count; i++)
        {
            Scatter(i);
            depths[i] = Mathf.Lerp(Back, Front, (i + Random.value) / Count);

            //細長いひし形。0:前の端、1と2:中央の両側、3:後ろの端
            int v = i * 4, t = i * 6;
            triangles[t] = v;
            triangles[t + 1] = v + 1;
            triangles[t + 2] = v + 2;
            triangles[t + 3] = v + 2;
            triangles[t + 4] = v + 1;
            triangles[t + 5] = v + 3;
        }

        mesh = new Mesh();
        mesh.name = "SpeedLines";
        mesh.MarkDynamic();
        mesh.vertices = vertices;
        mesh.colors32 = colors;
        mesh.triangles = triangles;
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100f);     //常にカメラの周りにあるので、範囲は固定でよい

        GameObject lineObj = new GameObject("SpeedLines", typeof(MeshFilter), typeof(MeshRenderer));
        lineObj.transform.SetParent(this.transform, false);
        lineObj.GetComponent<MeshFilter>().sharedMesh = mesh;

        lineRenderer = lineObj.GetComponent<MeshRenderer>();
        //Sprites/Defaultは Always Included Shaders に入っているため、ビルドでも必ず見つかる
        lineRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;
        lineRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        lineRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        lineRenderer.enabled = false;
    }

    void OnDestroy()
    {
        //シーンを読み直すたびに作るので、残さない
        if (lineRenderer != null) Destroy(lineRenderer.sharedMaterial);
        if (mesh != null) Destroy(mesh);
    }

    void Scatter(int i)
    {
        angles[i] = Random.Range(0f, 2f * Mathf.PI);
        radii[i] = Random.Range(MinRadius, MaxRadius);
        lengths[i] = Random.Range(MinLength, MaxLength);
    }

    void LateUpdate()
    {
        float strength = playerCamera.SpeedFeel;
        bool visible = strength > 0.05f;
        Vector3 velocity = playerBody.velocity;
        float speed = velocity.magnitude;

        if (visible && speed > 1f)
        {
            Vector3 direction = velocity / speed;
            flow = lineRenderer.enabled ? Vector3.Slerp(flow, direction, 1f - Mathf.Exp(-8f * Time.deltaTime)) : direction;
        }
        if (lineRenderer.enabled != visible) lineRenderer.enabled = visible;
        if (!visible) return;

        //カメラから見た座標で計算する。視点を回しても、線は進む向きに沿ったまま
        Vector3 forward = this.transform.InverseTransformDirection(flow);
        Vector3 worldRight = Vector3.Cross(Mathf.Abs(flow.y) < 0.9f ? Vector3.up : Vector3.right, flow).normalized;
        Vector3 right = this.transform.InverseTransformDirection(worldRight);
        Vector3 up = this.transform.InverseTransformDirection(Vector3.Cross(flow, worldRight));
        float step = speed * FlowScale * Time.deltaTime;

        for (int i = 0; i < Count; i++)
        {
            depths[i] -= step;
            if (depths[i] < Back)
            {
                depths[i] = Front - Mathf.Repeat(Back - depths[i], Front - Back);
                Scatter(i);
            }

            Vector3 center = (right * Mathf.Cos(angles[i]) + up * Mathf.Sin(angles[i])) * radii[i] + forward * depths[i];
            Vector3 half = forward * (0.5f * lengths[i]);
            Vector3 side = Vector3.Cross(forward, center).normalized * HalfWidth;   //細い面をカメラへ向ける

            //現れるときと消えるときは、少しずつ透明にする
            float fade = Mathf.Clamp01((Front - depths[i]) / 10f) * Mathf.Clamp01((depths[i] - Back) / 3f);
            Color32 color = new Color32(255, 255, 255, (byte)(255f * MaxAlpha * strength * fade));

            int v = i * 4;
            vertices[v] = center + half;
            vertices[v + 1] = center + side;
            vertices[v + 2] = center - side;
            vertices[v + 3] = center - half;
            colors[v + 1] = color;
            colors[v + 2] = color;
            colors[v] = colors[v + 3] = new Color32(255, 255, 255, 0);
        }
        mesh.vertices = vertices;
        mesh.colors32 = colors;
    }
}
