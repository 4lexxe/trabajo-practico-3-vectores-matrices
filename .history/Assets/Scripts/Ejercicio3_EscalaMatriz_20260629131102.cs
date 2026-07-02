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
    public float consoleLogInterval = 1f;
    private float logTimer;

    void Update()
    {
        logTimer += Time.deltaTime;
        if (logTimer >= consoleLogInterval)
        {
            logTimer = 0f;
            PrintMatrixInfo();
        }
    }

    void PrintMatrixInfo()
    {
        Matrix4x4 escala = Matrix4x4.Scale(
            new Vector3(escalaX, escalaY, 1));

        Vector3[] transformados = new Vector3[4];

        for (int i = 0; i < vertices.Length; i++)
        {
            transformados[i] =
                escala.MultiplyPoint3x4(vertices[i]);
        }

        Debug.Log("====== EJERCICIO 3 — ESCALA MATRIZ ======");
        Debug.Log("Matriz de Escala: " + escalaX + ", " + escalaY);
        
        for (int i = 0; i < vertices.Length; i++)
        {
            Debug.Log("Vértice " + i + " Original: " + vertices[i].ToString("F2") + 
                      " → Transformado: " + transformados[i].ToString("F2"));
        }
    }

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
}
