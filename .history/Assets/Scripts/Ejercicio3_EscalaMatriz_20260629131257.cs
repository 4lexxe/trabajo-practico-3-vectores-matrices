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
