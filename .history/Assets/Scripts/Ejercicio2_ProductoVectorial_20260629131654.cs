using UnityEngine;

public class Ejercicio2_ProductoVectorial : MonoBehaviour
{
    [Header("Dirección actual del vehículo")]
    public Vector2 v = new Vector2(5, 2);

    [Header("Tramos posibles")]
    public Vector2 wA = new Vector2(3, -1);
    public Vector2 wB = new Vector2(2, 4);

    public float consoleLogInterval = 2f;
    private float logTimer;

    float resultadoA;
    float resultadoB;

    string giroA;
    string giroB;

    void Update()
    {
        resultadoA = ProductoVectorial(v, wA);
        resultadoB = ProductoVectorial(v, wB);

        giroA = resultadoA > 0 ? "GIRAR A LA IZQUIERDA" : "GIRAR A LA DERECHA";
        giroB = resultadoB > 0 ? "GIRAR A LA IZQUIERDA" : "GIRAR A LA DERECHA";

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

    void PrintConsoleInfo()
    {
        Debug.Log("====== EJERCICIO 2 — PRODUCTO VECTORIAL ======");
        Debug.Log("v = " + v);
        Debug.Log("");
        Debug.Log("Con wA = " + wA);
        Debug.Log("Producto Vectorial (Z): " + resultadoA.ToString("F2"));
        Debug.Log("Sentido: " + giroA);
        Debug.Log("");
        Debug.Log("Con wB = " + wB);
        Debug.Log("Producto Vectorial (Z): " + resultadoB.ToString("F2"));
        Debug.Log("Sentido: " + giroB);
    }

    void OnDrawGizmos()
    {
        float escala = 0.5f;

        Vector3 origen = transform.position;

        // Vector velocidad
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origen,
            origen + new Vector3(v.x, 0, v.y) * escala);

        // Vector A
        Gizmos.color = ProductoVectorial(v, wA) > 0 ?
            Color.green : Color.red;

        Gizmos.DrawLine(origen,
            origen + new Vector3(wA.x, 0, wA.y) * escala);

        // Vector B
        Gizmos.color = ProductoVectorial(v, wB) > 0 ?
            Color.green : Color.red;

        Gizmos.DrawLine(origen,
            origen + new Vector3(wB.x, 0, wB.y) * escala);
    }
}
