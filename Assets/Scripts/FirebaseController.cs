using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FirebaseController : MonoBehaviour
{
    public static FirebaseController Instance;
    private DatabaseReference _db;
    private bool _conectado = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            if (task.Result == DependencyStatus.Available)
            {
                _db = FirebaseDatabase.DefaultInstance.RootReference;
                _conectado = true;
                Debug.Log("TP: Firebase Conectado.");
            }
        });
    }

    // GUARDAR 
    public void GuardarResultado(float ang, float f, float m, bool acierto, float dist, int objs)
    {
        if (!_conectado) return;

        FBData nuevoDato = new FBData(ang, f, m, acierto, dist, objs);
        string json = JsonUtility.ToJson(nuevoDato);

        _db.Child("tp_resultados").Push().SetRawJsonValueAsync(json);
        Debug.Log("TP: Datos subidos a la nube.");
    }

    // RECUPERAR
    public async Task<string> DescargarHistorial()
    {
        if (!_conectado) return "Sin conexión...";

        var snapshot = await _db.Child("tp_resultados").GetValueAsync();

        if (!snapshot.Exists) return "No hay historial.";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        int contador = 1;

        foreach (var child in snapshot.Children)
        {
            FBData d = JsonUtility.FromJson<FBData>(child.GetRawJsonValue());

            sb.AppendLine($"#{contador} | Ángulo: {d.angulo:F0}° | Fuerza: {d.fuerza:F0} | Res: {d.resultadoImpacto} ({d.distancia:F1}m)");
            contador++;
        }

        return sb.ToString();
    }
}