using UnityEngine;

/// <summary>
/// プロペラの回転残像。4枚の羽根の位置に、半透明の円盤を重ねて表示する。
/// 円盤4枚を1つのメッシュにまとめ、メッシュとマテリアルは全ドローンで共有する（1機につき描画命令は1回）。
/// Drone.cs の Start から追加される。
/// </summary>
public class PropellerBlur : MonoBehaviour
{
    const int Segments = 24;            //円の分割数
    const float Radius = 0.25f;         //円盤の半径（羽根の長さ0.5の半分）
    const float Height = 0.01f;         //羽根と重なってちらつかないよう、少し上に置く
    const float MaxAlpha = 0.35f;       //最も濃いときの不透明度
    const float FullPower = 1f;         //最も濃くなるプロペラの出力
    const float FadeSpeed = 1.5f;       //1秒あたりの濃さの変化量（出力の細かい揺れでちらつくのを防ぐ）

    static readonly string[] bladeNames = { "blade1", "blade2", "blade3", "blade4" };
    static readonly int colorId = Shader.PropertyToID("_Color");

    static Mesh sharedMesh;
    static Material sharedMaterial;

    Drone drone;
    MeshRenderer blurRenderer;
    MaterialPropertyBlock block;
    float alpha = 0f;

    void Start()
    {
        drone = this.GetComponent<Drone>();

        if (sharedMesh == null) sharedMesh = CreateMesh(this.transform);
        if (sharedMaterial == null)
        {
            //Sprites/Defaultは Always Included Shaders に入っているため、ビルドでも必ず見つかる
            sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        GameObject blurObj = new GameObject("PropellerBlur", typeof(MeshFilter), typeof(MeshRenderer));
        blurObj.layer = this.gameObject.layer;
        blurObj.transform.SetParent(this.transform, false);
        blurObj.GetComponent<MeshFilter>().sharedMesh = sharedMesh;

        blurRenderer = blurObj.GetComponent<MeshRenderer>();
        blurRenderer.sharedMaterial = sharedMaterial;
        blurRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        blurRenderer.receiveShadows = false;
        blurRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        blurRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        blurRenderer.enabled = false;

        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        //操縦が止まっている（Droneが無効の）間はプロペラも止まるため、消していく
        float target = drone.enabled ? Mathf.Clamp01(drone.GetMaxPower() / FullPower) : 0f;
        float next = Mathf.MoveTowards(alpha, target, FadeSpeed * Time.deltaTime);
        if (next == alpha) return;
        alpha = next;

        blurRenderer.enabled = alpha > 0.01f;
        block.SetColor(colorId, new Color(1f, 1f, 1f, alpha * MaxAlpha));
        blurRenderer.SetPropertyBlock(block);
    }

    /// <summary>
    /// 円盤4枚をまとめたメッシュを作る。中心は薄く、外側ほど濃い。
    /// </summary>
    static Mesh CreateMesh(Transform droneTf)
    {
        const int vertexPerDisc = Segments + 1;
        Vector3[] vertices = new Vector3[vertexPerDisc * bladeNames.Length];
        Color[] colors = new Color[vertices.Length];
        int[] triangles = new int[Segments * 3 * bladeNames.Length];

        int t = 0;
        for (int d = 0; d < bladeNames.Length; d++)
        {
            Vector3 center = droneTf.Find(bladeNames[d]).localPosition + Vector3.up * Height;
            int first = d * vertexPerDisc;
            vertices[first] = center;
            colors[first] = new Color(1f, 1f, 1f, 0.3f);

            for (int i = 0; i < Segments; i++)
            {
                float angle = 2f * Mathf.PI * i / Segments;
                vertices[first + 1 + i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Radius;
                colors[first + 1 + i] = Color.white;

                triangles[t++] = first;
                triangles[t++] = first + 1 + (i + 1) % Segments;
                triangles[t++] = first + 1 + i;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "PropellerBlur";
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
