using UnityEngine;

public class Ejercicio4_ProductoEscalar : MonoBehaviour
{
    public Transform jugador;

    public float umbralDeteccion = 0.7f;
    public bool logConsoleInfo = true;
    public string jugadorTag = "Player";
    public float consoleLogInterval = 0.25f;

    private Vector3 direccion;
    private Vector3 direccionNormalizada;
    private float productoEscalar;
    private bool detectado;
    private bool warningMostrado;
    private float logTimer;
    
    [Header("Opciones de visualización en Game View")]
    public bool useLineRenderer = true;
    public float lineWidth = 0.05f;

    private LineRenderer lrTarget;
    private LineRenderer lrForward;

    void Start()
    {
        if (jugador == null && !string.IsNullOrEmpty(jugadorTag))
        {
            GameObject found = GameObject.FindWithTag(jugadorTag);
            if (found != null)
            {
                jugador = found.transform;
                Debug.Log("Ejercicio4_ProductoEscalar: jugador encontrado por tag '" + jugadorTag + "'.", this);
            }
        }

        if (useLineRenderer)
            CreateLineRenderers();
    }

    void Update()
    {
        if (jugador == null)
        {
            detectado = false;
            if (!warningMostrado)
            {
                Debug.LogWarning("Ejercicio4_ProductoEscalar: jugador no asignado en el inspector ni encontrado por tag.", this);
                warningMostrado = true;
            }
            return;
        }

        direccion = jugador.position - transform.position;
        direccionNormalizada = direccion.normalized;
        productoEscalar = Vector3.Dot(transform.forward,
                                      direccionNormalizada);
        detectado = productoEscalar > umbralDeteccion;

        if (logConsoleInfo)
        {
            logTimer += Time.deltaTime;
            if (logTimer >= consoleLogInterval)
            {
                logTimer = 0f;
                Debug.Log(GetConsoleInfo());
            }
        }
    }

    // --------------------------------------------------
    // Lógica matemática / Cálculos (dirección, producto escalar)
    // Separado de la UI / visualización
    // --------------------------------------------------

    void OnDrawGizmos()
    {
        if (jugador == null)
            return;

        Gizmos.color = detectado ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position,
                        jugador.position);
        DrawArrowHead(transform.position, jugador.position, 0.20f);

        Gizmos.color = Color.yellow;
        Vector3 forwardEnd = transform.position + transform.forward * 1.0f;
        Gizmos.DrawLine(transform.position, forwardEnd);
        DrawArrowHead(transform.position, forwardEnd, 0.12f);
    }

    void OnRenderObject()
    {
        if (jugador == null)
            return;

        Color lineColor = detectado ? Color.green : Color.red;
        Debug.DrawLine(transform.position, jugador.position, lineColor);

        Color forwardColor = Color.yellow;
        Vector3 forwardEnd = transform.position + transform.forward * 1.0f;
        Debug.DrawLine(transform.position, forwardEnd, forwardColor);
    }

    void LateUpdate()
    {
        // Actualiza LineRenderers para que sean visibles en Game View durante play
        if (!useLineRenderer || jugador == null)
            return;

        Color targetColor = detectado ? Color.green : Color.red;
        Vector3 start = transform.position;
        Vector3 end = jugador.position;

        if (lrTarget != null)
        {
            lrTarget.startColor = targetColor;
            lrTarget.endColor = targetColor;
            lrTarget.SetPosition(0, start);
            lrTarget.SetPosition(1, end);
        }

        if (lrForward != null)
        {
            Vector3 forwardEnd = transform.position + transform.forward * 1.0f;
            lrForward.startColor = Color.yellow;
            lrForward.endColor = Color.yellow;
            lrForward.SetPosition(0, start);
            lrForward.SetPosition(1, forwardEnd);
        }
    }

    private void CreateLineRenderers()
    {
        if (lrTarget == null)
            lrTarget = CreateLineRenderer("LR_Target", Color.green);
        if (lrForward == null)
            lrForward = CreateLineRenderer("LR_Forward", Color.yellow);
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

    private string GetConsoleInfo()
    {
        return "====== EJERCICIO 4 — PRODUCTO ESCALAR ========\n" +
               "Dirección (jugador-enemigo): " + direccion.ToString("F2") + "\n" +
               "Magnitud: " + direccion.magnitude.ToString("F4") + "\n" +
               "Normalizado: " + direccionNormalizada.ToString("F4") + "\n" +
               "Dot product: " + productoEscalar.ToString("F4") + "\n" +
               "Umbral: " + umbralDeteccion.ToString("F2") + "\n" +
               "Estado: " + (detectado ? "DETECTADO" : "NO DETECTADO");
    }
 
    // --------------------------------------------------
    // UI / Visualización (OnGUI, Gizmos, LineRenderers)
    // Separado de la lógica matemática / detección
    // --------------------------------------------------

    void OnGUI()
    {
        const int leftX = 20;
        const int baseY = 20;
        const int lineHeight = 20;

        GUI.Box(new Rect(leftX - 10, baseY - 10, 380, 140), "Punto 4: Producto Escalar / Visión");
        GUI.Label(new Rect(leftX, baseY + 0 * lineHeight, 360, lineHeight), "Jugador: " + (jugador ? jugador.name : "(no asignado)"));
        GUI.Label(new Rect(leftX, baseY + 1 * lineHeight, 360, lineHeight), "Dirección: " + direccion.ToString("F2"));
        GUI.Label(new Rect(leftX, baseY + 2 * lineHeight, 360, lineHeight), "Magnitud: " + direccion.magnitude.ToString("F4"));
        GUI.Label(new Rect(leftX, baseY + 3 * lineHeight, 360, lineHeight), "Dot: " + productoEscalar.ToString("F4") + "  Umbral: " + umbralDeteccion.ToString("F2"));
        GUI.Label(new Rect(leftX, baseY + 4 * lineHeight, 360, lineHeight), "Estado: " + (detectado ? "DETECTADO" : "NO DETECTADO"));
        GUI.Label(new Rect(leftX, baseY + 5 * lineHeight, 360, lineHeight), "Use Line Renderer: " + useLineRenderer + "  LineWidth: " + lineWidth);
    }

    private void DrawArrowHead(Vector3 from, Vector3 to, float size)
    {
        Vector3 direction = (to - from).normalized;
        if (direction == Vector3.zero)
            return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Vector3 right = lookRotation * Quaternion.Euler(0, 150, 0) * Vector3.forward;
        Vector3 left = lookRotation * Quaternion.Euler(0, -150, 0) * Vector3.forward;

        Gizmos.DrawLine(to, to + right * size);
        Gizmos.DrawLine(to, to + left * size);
    }
}