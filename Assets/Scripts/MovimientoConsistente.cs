using UnityEngine;

public class MovimientoConsistente : MonoBehaviour
{
    public Vector3 direccionObjetivo;

    public float velocidad = 2f;

    void Update()
    {
        Vector3 direccionNormalizada = direccionObjetivo.normalized;

        this.transform.Translate(direccionNormalizada * velocidad * Time.deltaTime);
    }
}
