using UnityEngine;
using System.Collections;

public class Hat : MonoBehaviour
{
    public Host hostActual;
    public float throwForce = 20f;
    public float tiempoRetorno = 2f;
    private Rigidbody rb;
    private bool regresando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (hostActual != null) AttachToHost(hostActual);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && hostActual != null && !regresando)
        {
            ThrowHat();
        }

        if (regresando && hostActual != null)
        {
            rb.isKinematic = true;
            Vector3 targetPos = hostActual.transform.position + Vector3.up * 1.2f;
            transform.position = Vector3.MoveTowards(transform.position, targetPos, Time.deltaTime * 15f);
            
            if (Vector3.Distance(transform.position, targetPos) < 0.1f)
            {
                regresando = false;
                AttachToHost(hostActual);
            }
        }
    }

    void ThrowHat()
    {
        // Lanza hacia el frente de la cámara
        Vector3 direccionDisparo = Camera.main.transform.forward;
        direccionDisparo.y = 0.1f; 

        hostActual.Liberar();
        transform.SetParent(null); 
        rb.isKinematic = false;
        rb.AddForce(direccionDisparo.normalized * throwForce, ForceMode.Impulse);

        StartCoroutine(CicloRetorno());
    }

    IEnumerator CicloRetorno()
    {
        yield return new WaitForSeconds(tiempoRetorno);
        if (transform.parent == null) regresando = true;
    }

    void OnTriggerEnter(Collider other)
    {
        Host nuevoHost = other.GetComponent<Host>();
        if (nuevoHost != null && nuevoHost != hostActual)
        {
            StopAllCoroutines();
            regresando = false;
            AttachToHost(nuevoHost);
        }
    }

    void AttachToHost(Host target)
    {
        hostActual = target;
        hostActual.Capturar();
        rb.isKinematic = true; 
        transform.SetParent(hostActual.transform);
        transform.localPosition = new Vector3(0, 1.2f, 0);
        transform.localRotation = Quaternion.identity; 
    }
}