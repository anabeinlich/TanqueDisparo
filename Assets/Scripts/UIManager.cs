using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Rotation Controls")]
    public Slider rotationXSlider;
    public Slider rotationYSlider;

    [Header("Shot Params")]
    public TMP_InputField forceInput;
    public TMP_InputField massInput;

    [Header("Shoot Button")]
    public Button fireButton;

    public float RotationX => rotationXSlider != null ? rotationXSlider.value : 0f;
    public float RotationY => rotationYSlider != null ? rotationYSlider.value : 0f;

    public float Force
    {
        get
        {
            float f;
            if (float.TryParse(forceInput.text, out f)) return f;
            return 20f;
        }
    }

    public float Mass
    {
        get
        {
            float m;
            if (float.TryParse(massInput.text, out m)) return m;
            return 1f;
        }
    }
}
