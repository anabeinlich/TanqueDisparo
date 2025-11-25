using UnityEngine;
using System;

[Serializable]
public class FBData 
{
    public float angulo;
    public float fuerza;
    public float masa;
    public string resultadoImpacto; // "Acierto" o "Fallo"
    public float distancia;
    public int objetosAfectados;

    public FBData(float ang, float f, float m, bool acerto, float dist, int objs)
    {
        this.angulo = ang;
        this.fuerza = f;
        this.masa = m;
        this.resultadoImpacto = acerto ? "ACIERTO" : "FALLO";
        this.distancia = dist;
        this.objetosAfectados = objs;
    }
}
