using UnityEngine;

public class VisionCono : MonoBehaviour
{
[SerializeField] private Transform objetivo;
    void Start()
    {
        if (objetivo == null)
        {
            Debug.LogError("OBJETIVO ES NULL");
        }
        else
        {
            Debug.Log("Objetivo asignado: " + objetivo.name);
        }
    }

    void Update()
    {
        if (objetivo == null)
            return;

        Vector3 direccion = (objetivo.position - transform.position).normalized;

        float dot = Vector3.Dot(transform.forward, direccion);

        Debug.Log(dot);
    }
}