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
            Debug.Log(GetConsoleInfo());
        }
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10,10,380,300));

        GUILayout.Label("Visualización");
        GUILayout.Label("Dirección (jugador-enemigo): " + direccion);
        GUILayout.Label("Magnitud: " + direccion.magnitude);
        GUILayout.Label("Normalizado: " + direccionNormalizada);
        GUILayout.Label("Producto Escalar: " + productoEscalar.ToString("F4"));
        GUILayout.Label("Umbral: " + umbralDeteccion.ToString("F2"));
        GUILayout.Label("Estado: " + (detectado ? "DETECTADO" : "NO DETECTADO"));
        GUILayout.Space(10);
        GUILayout.Label("Condición del Producto Escalar:");
        GUILayout.Label("> 0,7 -> DETECTADO: dentro del cono de visión.");
        GUILayout.Label("≤ 0,7 -> NO DETECTADO: fuera del campo visual.");

        GUILayout.EndArea();
    }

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

    private string GetConsoleInfo()
    {
        return "====== EJERCICIO 4 — PRODUCTO ESCALAR =======\n" +
               "Dirección (jugador-enemigo): " + direccion + "\n" +
               "Magnitud: " + direccion.magnitude.ToString("F4") + "\n" +
               "Normalizado: " + direccionNormalizada + "\n" +
               "Dot product: " + productoEscalar.ToString("F4") + "\n" +
               "Umbral: " + umbralDeteccion.ToString("F2") + "\n" +
               "Estado: " + (detectado ? "DETECTADO" : "NO DETECTADO") + "\n" +
               (detectado
                    ? "> 0,7 DETECTADO: El jugador se encuentra dentro del cono de visión del enemigo."
                    : "≤ 0,7 NO DETECTADO: El jugador está en los flancos o detrás del enemigo (fuera de su campo visual).\n") ;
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