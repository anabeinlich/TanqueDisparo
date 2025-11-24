using UnityEngine;

public class Block : MonoBehaviour
{
    private bool yaContado = false;

    private void OnJointBreak(float breakForce)
    {
        if (!yaContado && ContadorPiezas.Instance != null)
        {
            ContadorPiezas.Instance.RegistrarPiezaCaida();
            yaContado = true;
            Debug.Log($"Bloque derribado: {gameObject.name}");
        }
    }
}
