using UnityEngine;

public class Ejercicio4_ProductoEscalar : MonoBehaviour
{
    public Transform jugador;

    public float umbralDeteccion = 0.7f;
    public bool logConsoleInfo = true;

    private Vector3 direccion;
    private Vector3 direccionNormalizada;
    private float productoEscalar;
    private bool detectado;

    void Update()
    {
        if (jugador == null)
        {
            detectado = false;
            Debug.LogWarning("Ejercicio4_ProductoEscalar: jugador no asignado en el inspector.", this);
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
        GUILayout.BeginArea(new Rect(10,10,350,250));

        GUILayout.Label("Direccion: " + direccion);

        GUILayout.Label("Magnitud: " + direccion.magnitude);

        GUILayout.Label("Normalizado: " + direccionNormalizada);

        GUILayout.Label("Dot Product: " + productoEscalar);

        GUILayout.Label("Umbral: " + umbralDeteccion);

        GUILayout.Label("Estado: " +
            (detectado ? "DETECTADO" : "NO DETECTADO"));

        GUILayout.EndArea();
    }

    void OnDrawGizmos()
    {
        if(jugador == null)
            return;

        Gizmos.color = detectado ? Color.green : Color.red;

        Gizmos.DrawLine(transform.position,
                        jugador.position);
    }
}