using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform objetivo; 
    public float distancia = 5.0f;
    public float altura = 2.0f;
    public float velocidadRotacion = 120.0f;
    public float suavizado = 5.0f;

    private float anguloActual = 0f;

    void LateUpdate()
    {
        if (objetivo == null) return;

        //// Dentro del LateUpdate de CameraOrbit.cs
        if (Input.GetKey(KeyCode.LeftArrow)) anguloActual -= velocidadRotacion * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow)) anguloActual += velocidadRotacion * Time.deltaTime;

        // 2. Calcular la posición deseada alrededor del objetivo
        Quaternion rotacion = Quaternion.Euler(0, anguloActual, 0);
        Vector3 posicionDeseada = objetivo.position - (rotacion * Vector3.forward * distancia) + (Vector3.up * altura);

        // 3. Aplicar movimiento suave y mirar al objetivo
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, Time.deltaTime * suavizado);
        transform.LookAt(objetivo.position + Vector3.up * 0.5f);
    }
}