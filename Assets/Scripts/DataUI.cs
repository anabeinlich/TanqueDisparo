using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataUI : MonoBehaviour
{
    public GameObject panel;
    public GameObject rowPrefab;
    public Transform content;

    private bool abierto = false;

    private void Start()
    {
        panel.SetActive(false);
    }

    public void TogglePanel()
    {
        abierto = !abierto;
        panel.SetActive(abierto);

        if (abierto)
            ActualizarTabla();
    }

    public void ActualizarTabla()
    {
        // Limpia filas anteriores
        foreach (Transform t in content)
            Destroy(t.gameObject);

        // Toma la lista del manager
        var lista = ShotDataManager.Instance.registros;

        if (lista.Count == 0)
            return;

        foreach (var d in lista)
        {
            GameObject rowObj = Instantiate(rowPrefab, content);
            RowUI row = rowObj.GetComponent<RowUI>();

            // Asignar datos en los textos
            row.numeroDisparoText.text = d.numeroDisparo.ToString();
            row.fechaHoraText.text = d.fechaHora;
            row.fuerzaText.text = d.fuerzaAplicada.ToString();
            row.masaText.text = d.masaBala.ToString();
            row.tiempoVueloText.text = d.tiempoVuelo.ToString("0.00");
            row.puntoImpactoText.text = d.puntoImpacto.ToString();
            row.velocidadText.text = d.velocidadRelativa.ToString("0.0");
            row.impulsoText.text = d.impulsoColision.ToString("0.0");
            row.piezasText.text = d.piezasDerribadas.ToString();
        }
    }
}
