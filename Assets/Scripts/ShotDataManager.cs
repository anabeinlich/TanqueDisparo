using System.Collections.Generic;
using UnityEngine;

public class ShotDataManager : MonoBehaviour
{
    public static ShotDataManager Instance;

    public List<ShotData> registros = new List<ShotData>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void RegistrarTiro(ShotData data)
    {
        Debug.Log("REGISTRANDO TIRO DESDE: " + Time.frameCount);

        data.numeroDisparo = registros.Count + 1;
        registros.Add(data);
    }
}
