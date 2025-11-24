using UnityEngine;

public class ContadorPiezas : MonoBehaviour
{
    public static ContadorPiezas Instance;

    public int piezasUltimoTiro;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegistrarPiezaCaida()
    {
        piezasUltimoTiro++;
        Debug.Log("Pieza derribada, total este tiro: " + piezasUltimoTiro);
    }

    public void Reset()
    {
        piezasUltimoTiro = 0;
    }

    public void ResetContador()
    {
        piezasUltimoTiro = 0;
    }
}
