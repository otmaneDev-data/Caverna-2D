using UnityEngine;

// Emisión breve de partículas rosas y cian al recoger un Power Orb.
public static class ParticulasOrbe
{
    public static void Crear(Vector3 posicion)
    {
        GameObject objeto = new GameObject("Partículas de orbe");
        objeto.transform.position = posicion;
        ParticleSystem sistema = objeto.AddComponent<ParticleSystem>();
        sistema.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var principal = sistema.main;
        principal.duration = 0.7f;
        principal.loop = false;
        principal.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
        principal.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
        principal.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        principal.startColor = new ParticleSystem.MinMaxGradient(Interfaz2D.Rosa, Interfaz2D.Cian);
        principal.simulationSpace = ParticleSystemSimulationSpace.World;
        var emision = sistema.emission;
        emision.enabled = false;
        var forma = sistema.shape;
        forma.shapeType = ParticleSystemShapeType.Circle;
        forma.radius = 0.15f;
        objeto.GetComponent<ParticleSystemRenderer>().sortingOrder = 10;
        sistema.Play();
        sistema.Emit(24);
        Object.Destroy(objeto, 1f);
    }
}
