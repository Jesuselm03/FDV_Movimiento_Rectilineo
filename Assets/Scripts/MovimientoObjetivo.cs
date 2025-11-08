using UnityEngine;

public class MovimientoObjetivo : MonoBehaviour
{
    public Transform objetivo;

    public float velocidad = 1.0f;

    private Transform miTransform;

    void Start()
    {
        miTransform = transform;
    }

    void Update()
    {
        if (objetivo == null)
        {
            return;
        }

        miTransform.LookAt(objetivo.position);

        Vector3 direccion = objetivo.position - miTransform.position;

        Debug.DrawRay(miTransform.position, direccion, Color.red);

        miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
    }
}
