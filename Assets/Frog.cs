using UnityEngine;

public class Frog : Host
{
    public float fuerzaSalto = 6f;

    protected override void EjecutarMovimiento()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            
            Vector3 direccionInput = new Vector3(h, 0, v).normalized;
            
            // Si no presionas nada, salta hacia adelante de donde mira la rana
            if (direccionInput == Vector3.zero) direccionInput = transform.forward;
            else transform.rotation = Quaternion.LookRotation(direccionInput);

            Vector3 impulsoFinal = (Vector3.up * 1.5f + direccionInput).normalized;
            rb.AddForce(impulsoFinal * fuerzaSalto, ForceMode.Impulse);
        }
    }
}