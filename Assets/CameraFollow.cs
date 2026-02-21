using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Hat hatScript; // Arrastraremos el sombrero aquí
    public Vector3 offset = new Vector3(0, 5, -7); // Distancia detrás del animal
    public float suavizado = 0.125f; // Para que no sea un movimiento brusco

    void LateUpdate() // LateUpdate es mejor para cámaras
    {
        if (hatScript != null && hatScript.hostActual != null)
        {
            // El objetivo es el animal que tiene el sombrero
            Transform objetivo = hatScript.hostActual.transform;
            
            // Calculamos la posición deseada
            Vector3 posicionDeseada = objetivo.position + offset;
            
            // Interpolación lineal (Lerp) para un movimiento suave
            Vector3 posicionSuave = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
            
            transform.position = posicionSuave;

            // Que la cámara siempre mire al animal
            transform.LookAt(objetivo);
        }
    }
}