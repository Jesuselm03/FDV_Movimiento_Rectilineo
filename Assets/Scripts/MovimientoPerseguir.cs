using UnityEngine;

public class MovimientoPerseguir : MonoBehaviour
{
    public Transform objetivo;

    public float velocidad = 2f;
    
    public float aumentoVelocidad = 1f;

    private Transform miTransform;

    void Start()
    {
        miTransform = transform;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            velocidad = velocidad + aumentoVelocidad;
        }

        if (objetivo == null)
            return;

        miTransform.LookAt(objetivo.position);

        
        Vector3 direccion = objetivo.position - miTransform.position;

        miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
    }
}
