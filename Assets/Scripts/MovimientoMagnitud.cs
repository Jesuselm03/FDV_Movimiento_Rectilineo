using UnityEngine;

public class PerseguirConMagnitud : MonoBehaviour
{
    public Transform objetivo;
    public float velocidad = 2f;
    public float aumentoVelocidad = 1f;

    public float precision = 0.5f; 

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

        Vector3 direccion = objetivo.position - miTransform.position;

        if (direccion.magnitude > precision)
        {
            miTransform.LookAt(objetivo.position);
            miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
        }
        
    }
}
