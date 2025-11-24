using UnityEngine;
using TMPro;

public class RowUI : MonoBehaviour
{
    public TMP_Text numeroDisparoText;
    public TMP_Text fechaHoraText;
    public TMP_Text fuerzaText;
    public TMP_Text masaText;
    public TMP_Text tiempoVueloText;
    public TMP_Text puntoImpactoText;
    public TMP_Text velocidadText;
    public TMP_Text impulsoText;
    public TMP_Text piezasText;

    public void SetData(ShotData data)
    {
        numeroDisparoText.text = data.numeroDisparo.ToString();
        fechaHoraText.text = data.fechaHora;
        fuerzaText.text = data.fuerzaAplicada.ToString("F2");
        masaText.text = data.masaBala.ToString("F2");
        tiempoVueloText.text = data.tiempoVuelo.ToString("F2");

        puntoImpactoText.text =
            $"({data.puntoImpacto.x:F2}, {data.puntoImpacto.y:F2}, {data.puntoImpacto.z:F2})";

        velocidadText.text = data.velocidadRelativa.ToString("F2");
        impulsoText.text = data.impulsoColision.ToString("F2");
        piezasText.text = data.piezasDerribadas.ToString();
    }
}
