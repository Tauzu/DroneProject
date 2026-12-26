using UnityEngine;

/// <summary>
/// 磁場がONの間、磁場の端から機体へ向かって縮む水平なリングを表示し、引き寄せる力が働いていることを示す。
/// リング1本だけで、メッシュとマテリアルは全ドローンで共有する（1機につき描画命令は1回、磁場がONの間だけ）。
/// 磁場のオブジェクト（MagneticField.cs）の Start から追加されるため、磁場がOFFになると一緒に消える。
/// </summary>
public class MagnetRing : MonoBehaviour
{
    const int Segments = 48;            //円の分割数
    const float Width = 0.06f;          //リングの幅（外側の半径を1としたとき）
    const float FieldRadius = 0.5f;     //磁場の球の半径（ローカル座標。球の大きさは親の拡大率で決まる）
    const float EndScale = 0.15f;       //縮み終わりの大きさ（磁場の半径を1としたとき）
    const float Period = 1.2f;          //1回縮むのにかかる秒数
    const float MaxAlpha = 0.5f;        //最も濃いときの不透明度

    static readonly Color ringColor = new Color(0.6f, 1f, 0.5f, 1f);
    static readonly int colorId = Shader.PropertyToID("_Color");

    static Mesh sharedMesh;
    static Material sharedMaterial;

    Transform ringTf;
    MeshRenderer ringRenderer;
    MaterialPropertyBlock block;
    float phase = 0f;   //縮み具合（0:磁場の端 ～ 1:機体の近く）

    void Awake()
    {
        if (sharedMesh == null) sharedMesh = CreateMesh();
        if (sharedMaterial == null)
        {
            //Sprites/Defaultは Always Included Shaders に入っているため、ビルドでも必ず見つかる
            sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            sharedMaterial.renderQueue = 3001;  //中心が同じ磁場の球と描画順が入れ替わってちらつかないよう、必ず後に描く
        }

        GameObject ringObj = new GameObject("MagnetRing", typeof(MeshFilter), typeof(MeshRenderer));
        ringObj.layer = this.gameObject.layer;
        ringTf = ringObj.transform;
        ringTf.SetParent(this.transform, false);
        ringObj.GetComponent<MeshFilter>().sharedMesh = sharedMesh;

        ringRenderer = ringObj.GetComponent<MeshRenderer>();
        ringRenderer.sharedMaterial = sharedMaterial;
        ringRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ringRenderer.receiveShadows = false;
        ringRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        ringRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;

        block = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        phase = 0f;     //磁場をONにするたびに、端から始める
        Apply();
    }

    void LateUpdate()
    {
        phase = Mathf.Repeat(phase + Time.deltaTime / Period, 1f);
        Apply();
    }

    void Apply()
    {
        ringTf.rotation = Quaternion.identity;  //機体が傾いても水平に保つ
        ringTf.localScale = Vector3.one * FieldRadius * Mathf.Lerp(1f, EndScale, phase);

        //始まりと終わりは透明にして、縮み終わりから端へ戻る瞬間を見せない
        Color color = ringColor;
        color.a = MaxAlpha * Mathf.Sin(phase * Mathf.PI);
        block.SetColor(colorId, color);
        ringRenderer.SetPropertyBlock(block);
    }

    /// <summary>
    /// 外側の半径が1の水平なリングを作る。幅の中央が濃く、内と外の縁へ向かって透明になる。
    /// </summary>
    static Mesh CreateMesh()
    {
        const int Loops = 3;    //内の縁、幅の中央、外の縁
        Vector3[] vertices = new Vector3[Segments * Loops];
        Color[] colors = new Color[vertices.Length];
        int[] triangles = new int[Segments * (Loops - 1) * 6];

        int t = 0;
        for (int i = 0; i < Segments; i++)
        {
            float angle = 2f * Mathf.PI * i / Segments;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            int next = (i + 1) % Segments;

            for (int loop = 0; loop < Loops; loop++)
            {
                int index = i * Loops + loop;
                vertices[index] = direction * (1f - Width * (Loops - 1 - loop) / (Loops - 1));
                colors[index] = new Color(1f, 1f, 1f, loop == 1 ? 1f : 0f);

                if (loop == Loops - 1) continue;
                int nextIndex = next * Loops + loop;
                triangles[t++] = index;
                triangles[t++] = nextIndex;
                triangles[t++] = index + 1;
                triangles[t++] = index + 1;
                triangles[t++] = nextIndex;
                triangles[t++] = nextIndex + 1;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "MagnetRing";
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
