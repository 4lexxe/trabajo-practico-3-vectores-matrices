using UnityEngine;

public class Ejercicio3_EscalaMatriz : MonoBehaviour
{
    // Cuadrado original
    Vector3[] vertices =
    {
        new Vector3(-1,-1,0),
        new Vector3( 1,-1,0),
        new Vector3( 1, 1,0),
        new Vector3(-1, 1,0)
    };

    // Escala
    public float escalaX = 2f;
    public float escalaY = 0.5f;
    public float consoleLogInterval = 2f;
    private float logTimer;
    
    [Header("Opciones de visualización en Game View")]
    public bool useLineRenderer = true;
    public float lineWidth = 0.05f;

    private LineRenderer lrOriginal;
    private LineRenderer lrTransformada;

    void Update()
    {
        logTimer += Time.deltaTime;
        if (logTimer >= consoleLogInterval)
        {
            logTimer = 0f;
            PrintMatrixInfo();
        }
    }

    void Start()
    {
        if (useLineRenderer)
            CreateLineRenderers();
    }

    void PrintMatrixInfo()
    {
        Matrix4x4 trsMatrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
        Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;

        Debug.Log("====== PUNTO 3: TRANSFORMACIONES CON Matrix4x4.TRS() ======");
        Debug.Log("--- Matrix4x4.TRS (transform.position, transform.rotation, transform.localScale) ---\n" + MatrixToString(trsMatrix));
        Debug.Log("--- transform.localToWorldMatrix ---\n" + MatrixToString(localToWorldMatrix));
        Debug.Log("(Ambas matrices deben ser iguales)");
    }

    string MatrixToString(Matrix4x4 matrix)
    {
        return string.Format(
            " | {0:F4}   {1:F4}   {2:F4}   {3:F4} |\n" +
            " | {4:F4}   {5:F4}   {6:F4}   {7:F4} |\n" +
            " | {8:F4}   {9:F4}   {10:F4}   {11:F4} |\n" +
            " | {12:F4}   {13:F4}   {14:F4}   {15:F4} |",
            matrix[0, 0], matrix[0, 1], matrix[0, 2], matrix[0, 3],
            matrix[1, 0], matrix[1, 1], matrix[1, 2], matrix[1, 3],
            matrix[2, 0], matrix[2, 1], matrix[2, 2], matrix[2, 3],
            matrix[3, 0], matrix[3, 1], matrix[3, 2], matrix[3, 3]
        );
    }

    // --------------------------------------------------
    // UI / Visualización (Gizmos, LineRenderers, OnGUI)
    // Separado de la lógica matemática / de matrices
    // --------------------------------------------------

    void OnDrawGizmos()
    {
        Matrix4x4 escala = Matrix4x4.Scale(
            new Vector3(escalaX, escalaY, 1));

        Vector3[] transformados = new Vector3[4];

        for(int i=0;i<vertices.Length;i++)
        {
            transformados[i] =
                escala.MultiplyPoint3x4(vertices[i]);
        }

        DibujarFigura(vertices, Color.cyan);

        DibujarFigura(transformados, Color.magenta);

        Gizmos.color = Color.yellow;

        for(int i=0;i<4;i++)
        {
            Gizmos.DrawLine(vertices[i], transformados[i]);
        }
    }

    void LateUpdate()
    {
        if (!useLineRenderer)
            return;

        Matrix4x4 escala = Matrix4x4.Scale(new Vector3(escalaX, escalaY, 1));
        Vector3[] transformados = new Vector3[vertices.Length + 1];
        Vector3[] originales = new Vector3[vertices.Length + 1];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 origWorld = transform.position + vertices[i];
            originales[i] = origWorld;

            Vector3 t = escala.MultiplyPoint3x4(vertices[i]);
            Vector3 tWorld = transform.position + t;
            transformados[i] = tWorld;
        }
        // cerrar polígono
        originales[vertices.Length] = originales[0];
        transformados[vertices.Length] = transformados[0];

        if (lrOriginal != null)
        {
            lrOriginal.positionCount = originales.Length;
            lrOriginal.SetPositions(originales);
        }

        if (lrTransformada != null)
        {
            lrTransformada.positionCount = transformados.Length;
            lrTransformada.SetPositions(transformados);
        }
    }

    private void CreateLineRenderers()
    {
        if (lrOriginal == null)
            lrOriginal = CreateLineRenderer("LR_Original", Color.cyan);
        if (lrTransformada == null)
            lrTransformada = CreateLineRenderer("LR_Transformada", Color.magenta);
    }

    private LineRenderer CreateLineRenderer(string name, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.numCapVertices = 8;
        lr.loop = false;
        lr.startColor = color;
        lr.endColor = color;
        return lr;
    }

    void DibujarFigura(Vector3[] puntos, Color color)
    {
        Gizmos.color = color;

        for(int i=0;i<puntos.Length;i++)
        {
            Gizmos.DrawLine(
                puntos[i],
                puntos[(i+1)%puntos.Length]);
        }
    }

    void OnGUI()
    {
        const int leftX = 20;
        const int baseY = 20;
        const int lineHeight = 20;

        GUI.Box(new Rect(leftX - 10, baseY - 10, 420, 120), "Punto 3: Escala y Matriz");
        GUI.Label(new Rect(leftX, baseY + 0 * lineHeight, 400, lineHeight), "escalaX = " + escalaX + "  escalaY = " + escalaY);
        GUI.Label(new Rect(leftX, baseY + 1 * lineHeight, 400, lineHeight), "transform.position = " + transform.position.ToString("F2"));
        GUI.Label(new Rect(leftX, baseY + 2 * lineHeight, 400, lineHeight), "TRS (primera fila): " + MatrixToString(Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale)).Split('\n')[0]);
        GUI.Label(new Rect(leftX, baseY + 3 * lineHeight, 400, lineHeight), "(Gizmos: cian=original, magenta=transformado)");
    }
}
