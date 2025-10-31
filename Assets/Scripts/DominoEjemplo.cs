using UnityEngine;
using System.Collections;
using Cinemachine;

public class DominoEjemplo : MonoBehaviour
{
    [Header("Configuración de fichas")]
    [Tooltip("Fichas de dominó que caerán una detrás de otra")]
    public Rigidbody[] fichasDomino;

    [Tooltip("Retraso entre cada caída")]
    public float retraso = 0.3f;

    [Header("Impulso final para la esfera")]
    [Tooltip("Nombre del objeto que al ser tocado da fuerza extra a la esfera")]
    public string objetoFinal = "Ramp_CurveDown";

    [Tooltip("Fuerza adicional que se aplicará al tocar el objeto final")]
    public Vector3 fuerzaExtra = new Vector3(0, 0, 10f);

    [Header("Cámaras")]
    [Tooltip("Cámara que sigue a la pelota")]
    public CinemachineVirtualCamera camPelota;

    [Tooltip("Cámara que muestra la vista general final")]
    public CinemachineVirtualCamera camFinal;

    [Header("Movimiento panorámico de la cámara final")]
    [Tooltip("Centro alrededor del cual rotará la cámara final")]
    public Transform puntoCentral;

    [Tooltip("Velocidad de rotación de la cámara final")]
    public float velocidadRotacion = 10f;

    private bool activado = false;
    private bool camaraFinalActiva = false;

    private void OnCollisionEnter(Collision collision)
    {
        // Inicia la caída del dominó si la esfera toca la primera ficha
        if (!activado && collision.gameObject.CompareTag("Player"))
        {
            activado = true;
            StartCoroutine(CaidaEnCadena());
        }

        // Detecta si la esfera toca el objeto final
        if (collision.gameObject.name == objetoFinal && collision.gameObject.CompareTag("Player"))
        {
            Rigidbody esferaRb = collision.gameObject.GetComponent<Rigidbody>();
            if (esferaRb != null)
            {
                esferaRb.AddForce(fuerzaExtra, ForceMode.Impulse);
                Debug.Log("Impulso final aplicado a la esfera.");
            }

            // Cambiar de cámara al plano general
            if (camPelota != null && camFinal != null)
            {
                StartCoroutine(CambiarCamara());
            }
            else
            {
                Debug.LogWarning("No se asignaron las cámaras en el Inspector.");
            }
        }
    }

    private IEnumerator CaidaEnCadena()
    {
        foreach (Rigidbody rb in fichasDomino)
        {
            rb.isKinematic = false;
            yield return new WaitForSeconds(retraso);
        }
    }

    private IEnumerator CambiarCamara()
    {
        Debug.Log("Esperando para cambiar a cámara final...");
        yield return new WaitForSeconds(1.5f);

        if (camPelota != null) camPelota.Priority = 5;
        if (camFinal != null) camFinal.Priority = 20;

        camaraFinalActiva = true;
        Debug.Log("Cámara final activada (Virtual Camera_Final)");
    }

    private void Update()
    {
        // Si la cámara final está activa, rota lentamente alrededor del punto central
        if (camaraFinalActiva && puntoCentral != null && camFinal != null)
        {
            camFinal.transform.RotateAround(
                puntoCentral.position,
                Vector3.up,
                velocidadRotacion * Time.deltaTime
            );
        }
    }
}
