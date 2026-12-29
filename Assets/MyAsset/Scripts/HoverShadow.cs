using UnityEngine;

/// <summary>
/// ホバリング中に、機体の真下の地面や屋根へ丸い影を重ねて、高さと真下の位置を分かりやすくする。
/// 円盤1枚だけで、メッシュとマテリアルは全ドローンで共有する（1機につき描画命令は1回、ホバリング中だけ）。
/// Drone.cs の Start から追加される。
/// </summary>
public class HoverShadow : MonoBehaviour
{
    const int Segments = 24;            //円の分割数
    const float MaxHeight = 30f;        //これより高いと影を出さない
    const float NearRadius = 0.9f;      //地面に近いときの半径
    const float FarRadius = 1.8f;       //MaxHeightでの半径
    const float MaxAlpha = 0.5f;        //最も濃いときの不透明度（円の中心）
    const float FadeSpeed = 2f;         //1秒あたりの濃さの変化量
    const float SurfaceOffset = 0.05f;  //地面と重なってちらつかないよう、少し浮かせる

    static readonly int colorId = Shader.PropertyToID("_Color");
    static readonly RaycastHit[] hits = new RaycastHit[16];

    static Mesh sharedMesh;
    static Material sharedMaterial;

    Drone drone;
    Transform shadowTf;
    MeshRenderer shadowRenderer;
    MaterialPropertyBlock block;
    float fade = 0f;    //ホバリングの開始と終了でなめらかに変わる濃さ（0～1）

    void Start()
    {
        drone = this.GetComponent<Drone>();

        if (sharedMesh == null) sharedMesh = CreateMesh();
        if (sharedMaterial == null)
        {
            //Sprites/Defaultは Always Included Shaders に入っているため、ビルドでも必ず見つかる
            sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        GameObject shadowObj = new GameObject("HoverShadow", typeof(MeshFilter), typeof(MeshRenderer));
        shadowObj.layer = this.gameObject.layer;
        shadowTf = shadowObj.transform;
        shadowTf.SetParent(this.transform, false);  //機体と一緒に消えるように子にする。位置と向きは毎フレーム決め直す
        shadowObj.GetComponent<MeshFilter>().sharedMesh = sharedMesh;

        shadowRenderer = shadowObj.GetComponent<MeshRenderer>();
        shadowRenderer.sharedMaterial = sharedMaterial;
        shadowRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        shadowRenderer.receiveShadows = false;
        shadowRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        shadowRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        shadowRenderer.enabled = false;

        block = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        fade = Mathf.MoveTowards(fade, drone.IsHovering() ? 1f : 0f, FadeSpeed * Time.deltaTime);

        RaycastHit ground;
        if (fade <= 0f || !FindGround(out ground))
        {
            if (shadowRenderer.enabled) shadowRenderer.enabled = false;
            return;
        }

        float height = ground.distance / MaxHeight;
        shadowTf.position = ground.point + ground.normal * SurfaceOffset;
        shadowTf.rotation = Quaternion.FromToRotation(Vector3.up, ground.normal);
        shadowTf.localScale = Vector3.one * Mathf.Lerp(NearRadius, FarRadius, height);

        block.SetColor(colorId, new Color(1f, 1f, 1f, fade * MaxAlpha * (1f - height)));
        shadowRenderer.SetPropertyBlock(block);
        shadowRenderer.enabled = true;
    }

    /// <summary>
    /// 真下で最も近い、地面や建物の面を探す。自機と、動いている物（破片・弾・荷物など）は除く。
    /// </summary>
    bool FindGround(out RaycastHit ground)
    {
        ground = default(RaycastHit);
        bool found = false;
        int count = Physics.RaycastNonAlloc(this.transform.position, Vector3.down, hits, MaxHeight,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (found && hits[i].distance >= ground.distance) continue;
            Rigidbody body = hits[i].rigidbody;
            if (body != null && !body.isKinematic) continue;
            if (hits[i].transform.IsChildOf(this.transform)) continue;
            ground = hits[i];
            found = true;
        }
        return found;
    }

    /// <summary>
    /// 半径1の水平な円盤を作る。中心が濃く、縁へ向かって透明になる。
    /// </summary>
    static Mesh CreateMesh()
    {
        Vector3[] vertices = new Vector3[Segments + 1];
        Color[] colors = new Color[vertices.Length];
        int[] triangles = new int[Segments * 3];

        vertices[0] = Vector3.zero;
        colors[0] = Color.black;
        for (int i = 0; i < Segments; i++)
        {
            float angle = 2f * Mathf.PI * i / Segments;
            vertices[1 + i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            colors[1 + i] = new Color(0f, 0f, 0f, 0f);

            triangles[3 * i] = 0;
            triangles[3 * i + 1] = 1 + (i + 1) % Segments;
            triangles[3 * i + 2] = 1 + i;
        }

        Mesh mesh = new Mesh();
        mesh.name = "HoverShadow";
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
