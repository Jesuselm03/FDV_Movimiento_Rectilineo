using UnityEngine;

public class ControladorCubo : MonoBehaviour
{
    public float velocidad = 5f;

    private Transform miTransform;

    void Start()
    {
        miTransform = transform;
    }

    void Update()
    {
        float inputHorizontal = Input.GetAxis("Horizontal");
        
        float inputVertical = Input.GetAxis("Vertical");

        Vector3 direccion = new Vector3(inputHorizontal, 0, inputVertical);

        miTransform.Translate(direccion * velocidad * Time.deltaTime, Space.World);
    }
}
