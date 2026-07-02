using UnityEngine;

public class Ejercicio2_ProductoVectorial : MonoBehaviour
{
    [Header("Dirección actual del vehículo")]
    public Vector2 v = new Vector2(5, 2);

    [Header("Tramos posibles")]
    public Vector2 wA = new Vector2(3, -1);
    public Vector2 wB = new Vector2(2, 4);

    [Header("Configuración de visualización")]
    public float gizmoScale = 0.5f;
    public float consoleLogInterval = 2f;

    private float logTimer;
    private float resultadoA;
    private float resultadoB;
    private string giroA;
    private string giroB;
    
    [Header("Opciones de visualización en Game View")]
    public bool useLineRenderer = true;
    public float lineWidth = 0.05f;

    private LineRenderer lrV;
    private LineRenderer lrA;
    private LineRenderer lrB;

    void Start()
    {
        if (useLineRenderer)
            CreateLineRenderers();
    }

    void LateUpdate()
    {
        if (!useLineRenderer)
            return;

        Vector3 origen = transform.position;
        Vector3 vEnd = origen + new Vector3(v.x, 0f, v.y) * gizmoScale;
        Vector3 aEnd = origen + new Vector3(wA.x, 0f, wA.y) * gizmoScale;
        Vector3 bEnd = origen + new Vector3(wB.x, 0f, wB.y) * gizmoScale;

        Color colorV = Color.cyan;
        Color colorA = resultadoA > 0f ? Color.green : resultadoA < 0f ? Color.red : Color.yellow;
        Color colorB = resultadoB > 0f ? Color.green : resultadoB < 0f ? Color.red : Color.yellow;

        if (lrV != null)
        {
            lrV.startColor = colorV;
            lrV.endColor = colorV;
            lrV.SetPosition(0, origen);
            lrV.SetPosition(1, vEnd);
        }

        if (lrA != null)
        {
            lrA.startColor = colorA;
            lrA.endColor = colorA;
            lrA.SetPosition(0, origen);
            lrA.SetPosition(1, aEnd);
        }

        if (lrB != null)
        {
            lrB.startColor = colorB;
            lrB.endColor = colorB;
            lrB.SetPosition(0, origen);
            lrB.SetPosition(1, bEnd);
        }
    }

    private void CreateLineRenderers()
    {
        if (lrV == null) lrV = CreateLineRenderer("LR_v", Color.cyan);
        if (lrA == null) lrA = CreateLineRenderer("LR_A", Color.green);
        if (lrB == null) lrB = CreateLineRenderer("LR_B", Color.green);
    }

    private LineRenderer CreateLineRenderer(string name, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.numCapVertices = 8;
        lr.startColor = color;
        lr.endColor = color;
        return lr;
    }

    void Update()
    {
        resultadoA = ProductoVectorial(v, wA);
        resultadoB = ProductoVectorial(v, wB);

        giroA = GetSentidoGiro(resultadoA);
        giroB = GetSentidoGiro(resultadoB);

        logTimer += Time.deltaTime;
        if (logTimer >= consoleLogInterval)
        {
            logTimer = 0f;
            PrintConsoleInfo();
        }
    }

    float ProductoVectorial(Vector2 a, Vector2 b)
    {
        return (a.x * b.y) - (a.y * b.x);
    }

    string GetSentidoGiro(float productoZ)
    {
        if (productoZ > 0f)
            return "Giro a la izquierda";
        if (productoZ < 0f)
            return "Giro a la derecha";
        return "Recto / Sin giro";
    }

    // --------------------------------------------------
    // UI / Visualización (OnGUI, Gizmos, LineRenderers)
    // Separado de la lógica matemática para mayor claridad
    // --------------------------------------------------

    void PrintConsoleInfo()
    {
        Debug.Log("====== EJERCICIO 2 — PRODUCTO VECTORIAL ======");
        Debug.Log("v = " + v + "  (Vector de velocidad)");
        Debug.Log("");
        Debug.Log("Tramo A: wA = " + wA);
        Debug.Log("Producto Vectorial Z = " + resultadoA.ToString("F2"));
        Debug.Log("Sentido de giro = " + giroA);
        Debug.Log("");
        Debug.Log("Tramo B: wB = " + wB);
        Debug.Log("Producto Vectorial Z = " + resultadoB.ToString("F2"));
        Debug.Log("Sentido de giro = " + giroB);
    }

    void OnGUI()
    {
        const int baseY = 20;
        const int leftX = 20;
        const int lineHeight = 22;

        GUI.Box(new Rect(leftX - 10, baseY - 10, 340, 170), "Punto 2: Sentido de Giro");
        GUI.Label(new Rect(leftX, baseY + 0 * lineHeight, 320, lineHeight), "Vector v = " + v);
        GUI.Label(new Rect(leftX, baseY + 1 * lineHeight, 320, lineHeight), "Vector wA = " + wA + " → Z = " + resultadoA.ToString("F2") + " → " + giroA);
        GUI.Label(new Rect(leftX, baseY + 2 * lineHeight, 320, lineHeight), "Vector wB = " + wB + " → Z = " + resultadoB.ToString("F2") + " → " + giroB);
        GUI.Label(new Rect(leftX, baseY + 3 * lineHeight, 320, lineHeight), "Fórmula Z = a.x*b.y - a.y*b.x");
        GUI.Label(new Rect(leftX, baseY + 4 * lineHeight, 320, lineHeight), "Color Gizmos: cian=v, verde=izquierda, rojo=derecha");
        GUI.Label(new Rect(leftX, baseY + 5 * lineHeight, 320, lineHeight), "Conclusión: No se necesita arcocoseno para decidir giro.");
    }

    void OnDrawGizmos()
    {
        Vector3 origen = transform.position;

        // Vector velocidad (cian)
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origen, origen + new Vector3(v.x, 0f, v.y) * gizmoScale);

        // Vector tramo A
        Gizmos.color = resultadoA > 0f ? Color.green : resultadoA < 0f ? Color.red : Color.yellow;
        Gizmos.DrawLine(origen, origen + new Vector3(wA.x, 0f, wA.y) * gizmoScale);

        // Vector tramo B
        Gizmos.color = resultadoB > 0f ? Color.green : resultadoB < 0f ? Color.red : Color.yellow;
        Gizmos.DrawLine(origen, origen + new Vector3(wB.x, 0f, wB.y) * gizmoScale);
    }
}
