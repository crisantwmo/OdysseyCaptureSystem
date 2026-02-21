using UnityEngine;

public class Elephant : Host
{
    public float velocidad = 5f;

    protected override void EjecutarMovimiento()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A, D
        float v = Input.GetAxisRaw("Vertical");   // W, S

        Vector3 direccion = new Vector3(h, 0, v).normalized;

        if (direccion.magnitude >= 0.1f)
        {
            rb.linearVelocity = new Vector3(direccion.x * velocidad, rb.linearVelocity.y, direccion.z * velocidad);
            // El objeto rota hacia donde camina independientemente de la cámara
            transform.rotation = Quaternion.LookRotation(direccion);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }
}