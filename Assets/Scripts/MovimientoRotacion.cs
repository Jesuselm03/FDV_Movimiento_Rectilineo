using UnityEngine;

public class MovimientoRotacion : MonoBehaviour
{
    public Transform objetivo;
    public float velocidad = 2f;
    public float aumentoVelocidad = 1f;
    public float distanciaMinima = 0.5f;

    public float velocidadGiro = 5f;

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

        float distancia = Vector3.Distance(miTransform.position, objetivo.position);

        if (distancia > distanciaMinima)
        {
            Vector3 direccion = objetivo.position - miTransform.position;
            
            if (direccion == Vector3.zero) return;

            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

            miTransform.rotation = Quaternion.Slerp(miTransform.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);

            miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
        }
    }
}
