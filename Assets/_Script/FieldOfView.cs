using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    [Header("Vision")]
    public float viewRadius = 12f;
    [Range(1f, 360f)] public float viewAngle = 360f;
    [Range(0f, 90f)] public float viewSoftAngle = 20f;
    public float viewFarSoftness = 1.5f;
    public int rayCount = 360;
    public float rayHeight = 1f;
    public LayerMask obstacleMask;
    public float originRadius = 1f;

    [Header("Vision à travers les murs")]
    public bool seeThroughActive = false;
    public float seeThroughRadius = 8f;
    [Range(1f, 360f)] public float seeThroughAngle = 60f;
    [Range(0f, 90f)] public float seeThroughSoftAngle = 20f;
    public float seeThroughFarSoftness = 1.5f;

    [Header("Overlay")]
    public Material overlayMaterial;
    public float overlayHeight = 10f;
    public float overlayRadius = 100f;

    const int VertsPerRay = 6;

    Mesh mesh;
    Vector3[] vertices;
    Color[] colors;

    void Start()
    {
        GameObject go = new GameObject("FOV Overlay");
        mesh = new Mesh();
        mesh.MarkDynamic();
        go.AddComponent<MeshFilter>().mesh = mesh;

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = overlayMaterial;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        vertices = new Vector3[rayCount * VertsPerRay];
        colors = new Color[rayCount * VertsPerRay];
        int[] triangles = new int[rayCount * 24];

        int[] pairA = { 0, 2, 3, 4 };
        int[] pairB = { 1, 3, 4, 5 };

        for (int i = 0; i < rayCount; i++)
        {
            int next = (i + 1) % rayCount;
            int t = i * 24;

            for (int p = 0; p < 4; p++)
            {
                int a = i * VertsPerRay + pairA[p];
                int b = i * VertsPerRay + pairB[p];
                int c = next * VertsPerRay + pairB[p];
                int d = next * VertsPerRay + pairA[p];

                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
    }

    static float SoftWeight(float diff, float half, float soft)
    {
        float start = Mathf.Max(0f, half - soft);
        if (diff <= start) return 1f;
        if (diff >= half) return 0f;
        return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, half, diff));
    }

    void LateUpdate()
    {
        Vector3 origin = transform.position;
        Vector3 rayOrigin = origin + Vector3.up * rayHeight;
        float yaw = transform.eulerAngles.y;
        float step = 360f / rayCount;

        float halfView = viewAngle * 0.5f;
        float halfThrough = seeThroughAngle * 0.5f;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = i * step;
            Vector3 dir = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 0f, Mathf.Cos(angle * Mathf.Deg2Rad));
            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(yaw, angle));

            bool inView = angleDiff <= halfView;
            float wView = viewAngle >= 360f ? 1f : SoftWeight(angleDiff, halfView, viewSoftAngle);
            float wThrough = seeThroughActive ? SoftWeight(angleDiff, halfThrough, seeThroughSoftAngle) : 0f;

            bool hit = false;
            float nearDist = 0f;
            if (inView)
            {
                hit = Physics.Raycast(rayOrigin, dir, out RaycastHit hitInfo, viewRadius, obstacleMask, QueryTriggerInteraction.Ignore);
                nearDist = hit ? hitInfo.distance : viewRadius;
            }
            nearDist = Mathf.Max(nearDist, originRadius);

            float farDist = wThrough > 0f ? Mathf.Max(nearDist, seeThroughRadius) : nearDist;

            float baseFade = (inView && !hit) ? viewFarSoftness : 0f;
            float fade = Mathf.Lerp(baseFade, seeThroughFarSoftness, wThrough);

            float aView = 1f - wView;
            float aThrough = 1f - (wThrough > 0f ? wThrough : wView);

            Vector3 p0 = origin + dir * originRadius;
            Vector3 p1 = origin + dir * nearDist;
            Vector3 p3 = origin + dir * farDist;
            Vector3 p4 = origin + dir * (farDist + fade);
            Vector3 p5 = origin + dir * overlayRadius;

            p0.y = overlayHeight;
            p1.y = overlayHeight;
            p3.y = overlayHeight;
            p4.y = overlayHeight;
            p5.y = overlayHeight;

            int v = i * VertsPerRay;
            vertices[v] = p0;
            vertices[v + 1] = p1;
            vertices[v + 2] = p1;
            vertices[v + 3] = p3;
            vertices[v + 4] = p4;
            vertices[v + 5] = p5;

            colors[v] = new Color(1f, 1f, 1f, aView);
            colors[v + 1] = new Color(1f, 1f, 1f, aView);
            colors[v + 2] = new Color(1f, 1f, 1f, aThrough);
            colors[v + 3] = new Color(1f, 1f, 1f, aThrough);
            colors[v + 4] = Color.white;
            colors[v + 5] = Color.white;
        }

        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.RecalculateBounds();
    }
}