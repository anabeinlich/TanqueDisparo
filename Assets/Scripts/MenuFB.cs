using UnityEngine;
using TMPro;
using Firebase;

public class MenuFB : MonoBehaviour
{
    public GameObject panelHistorial; 
    public TMP_Text textoLista;       

    private void Start()
    {
        if (panelHistorial != null)
            panelHistorial.SetActive(false);
    }

    public async void AlternarPanel()
    {
        bool estaAbierto = panelHistorial.activeSelf;

        if (estaAbierto)
        {
            panelHistorial.SetActive(false);
        }
        else
        {
            panelHistorial.SetActive(true);
            textoLista.text = "Cargando desde Firebase...";

            string textoFinal = await FirebaseController.Instance.DescargarHistorial();

            if (panelHistorial.activeSelf)
            {
                textoLista.text = textoFinal;
            }
        }
    }
}
