using UnityEngine;

public class MovimientoWorld : MonoBehaviour
{
    public Transform objetivo;
    public float velocidad = 2f;
    private Transform miTransform;

    void Start()
    {
        miTransform = transform;
    }

    void Update()
    {
        if (objetivo == null) return;

        miTransform.LookAt(objetivo.position);

        Vector3 direccion = objetivo.position - miTransform.position;

        miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
    }
}
