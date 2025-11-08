using UnityEngine;

public class MovimientoFijo : MonoBehaviour
{
    public Vector3 objetivo;

    void Start()
    {
        objetivo = objetivo * 0.2f;
    }

    void Update()
    {
        this.transform.Translate(objetivo);
    }
}