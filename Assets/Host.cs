using UnityEngine;

public abstract class Host : MonoBehaviour
{
    public bool tieneControl = false;
    protected Rigidbody rb;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    protected virtual void Update()
    {
        // Solo si tenemos el sombrero puesto, ejecutamos el movimiento
        if (tieneControl)
        {
            EjecutarMovimiento();
        }
    }

    // Este método es "abstracto": cada hijo (rana/elefante) decidirá CÓMO se mueve
    protected abstract void EjecutarMovimiento();

    public virtual void Capturar()
    {
        tieneControl = true;
    }

    public virtual void Liberar()
    {
        tieneControl = false;
        rb.linearVelocity = Vector3.zero; // Detenerlo al salir
    }
}