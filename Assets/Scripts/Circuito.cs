using UnityEngine;

public class Circuito : MonoBehaviour
{
    public Transform[] waypoints;

    public float velocidad = 3f;
    public float distanciaMinima = 0.5f;
    public float velocidadGiro = 5f;

    private int indiceWaypointActual = 0;

    private Transform miTransform;

    void Start()
    {
        miTransform = transform;
        
        if (waypoints.Length == 0)
        {
            this.enabled = false;
        }
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform objetivoActual = waypoints[indiceWaypointActual];

        float distancia = Vector3.Distance(miTransform.position, objetivoActual.position);

        if (distancia > distanciaMinima)
        {

            Vector3 direccion = objetivoActual.position - miTransform.position;
            
            if (direccion != Vector3.zero)
            {
                Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
                miTransform.rotation = Quaternion.Slerp(miTransform.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);
            }

            miTransform.Translate(direccion.normalized * velocidad * Time.deltaTime, Space.World);
        }
        else
        {
            indiceWaypointActual++;

            if (indiceWaypointActual >= waypoints.Length)
            {
                indiceWaypointActual = 0;
            }
        }
    }
}
