using Firebase;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;
    private float tiempoSalida;
    private float fuerza;
    private float masa;

    private bool registrado = false;


    public void Setup(float fuerzaDisparo, float masaBala)
    {
        fuerza = fuerzaDisparo;
        masa = masaBala;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = masa;
        tiempoSalida = Time.time;

    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("COLISION CON: " + collision.gameObject.name);

        if (registrado) return; 
        registrado = true;

        float tiempoVuelo = Time.time - tiempoSalida;

        // Obtener cantidad de piezas derribadas 
        int piezas = 0;
        if (ContadorPiezas.Instance != null)
            piezas = ContadorPiezas.Instance.piezasUltimoTiro;

        // Crear el registro de tiro
        ShotData data = new ShotData()
        {
            //numeroDisparo = ShotDataManager.Instance != null ? ShotDataManager.Instance.registros.Count + 1 : 1,
            fuerzaAplicada = fuerza,
            masaBala = masa,
            tiempoVuelo = tiempoVuelo,
            puntoImpacto = transform.position,
            velocidadRelativa = collision.relativeVelocity.magnitude,
            impulsoColision = collision.impulse.magnitude,
            piezasDerribadas = piezas,
            fechaHora = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        };

        // Registrar el tiro 
        if (ShotDataManager.Instance != null)
        {
            ShotDataManager.Instance.RegistrarTiro(data);
            Debug.Log($"Tiro registrado: Nº {data.numeroDisparo}, Fuerza={data.fuerzaAplicada}");
        }

        // Para firebase
        if (FirebaseController.Instance != null)
        {
            bool esAcierto = collision.gameObject.CompareTag("Objetivo"); 
            float anguloTiro = transform.rotation.eulerAngles.x;
            float distancia = Vector3.Distance(Vector3.zero, transform.position); 

            FirebaseController.Instance.GuardarResultado(
                anguloTiro,
                fuerza,
                masa,
                esAcierto,
                distancia,
                piezas 
            );
        }

        Destroy(gameObject, 5f);
    }
}
