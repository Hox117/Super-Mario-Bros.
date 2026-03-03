using UnityEngine;

/// <summary>
/// Clase que se encarga de gestionar las estadísticas del juego
/// </summary>
public class GameManager
{
    public int Puntos { get; private set; } = 0;

    public int PuntosTotales { get; private set; } = 0;

    public int Vidas { get; private set; } = 3;

    public int Monedas { get; private set; } = 0;

    public int TiempoTotal { get; private set; } = 0;

    public int contador = 0;

    public EstadosMario MarioState { get; private set; } = EstadosMario.child;

    /// <summary>
    /// agrega una moneda, si llega a 100 gana una vida
    /// </summary>
    public void AddCoin()
    {
        Monedas += 1;
        if (Monedas == 100)
        {
            ChangeVidas(1);
            Monedas = 0;
        }
        Main.eventManager.manageMonedas.Invoke();
    }

    /// <summary>
    /// Agrega puntos o los resta
    /// </summary>
    public void ChangePoints(int points)
    {
        Puntos += points;
        Debug.Log($"Points{Puntos}");
        Main.eventManager.managePoints.Invoke();
    }

    /// <summary>
    /// Agrega vidas o las resta, con un maximo de 99
    /// </summary>
    public void ChangeVidas(int vidas)
    {
        
            Vidas += vidas;
        if (Vidas >= 99)
            Vidas = 99;

            Debug.Log($"Vidas:{Vidas}");
        Main.eventManager.manageVidas.Invoke();
    }

    /// <summary>
    /// Registra el estado de Mario para no perderlo entre escenas
    /// </summary>
    /// <param name="state"></param>
    public void ChangeState(EstadosMario state)
    {
        MarioState = state;
        Main.eventManager.cambioEstado.Invoke();
    }

    /// <summary>
    /// Guarda el tiempo transcurrido
    /// </summary>
    public void ChangeTotalTime(int totalTime)
    {
        TiempoTotal += totalTime;
    }

    /// <summary>
    /// Guarda las stats necesarias y cambia a otro nivel
    /// </summary>
    /// <param name="nombreNiveles"></param>
    public void Win(NombreNiveles nombreNiveles)
    {
        PuntosTotales = Puntos;
        Puntos = 0;
        Main.levelManager.ChangeCheckpoint(NombreCheckpoint.None);
        Main.levelManager.ChangeLevel(nombreNiveles);
    }

    /// <summary>
    /// Crea un texto en el objeto que llama a la función con la puntuación indicada
    /// </summary>
    /// <param name="transform"> transform del que lo llama</param>
    /// <param name="points"> puntos a mostrar, si es 0 muestra 1UP</param>
    public void PointDrop(Transform transform, int points)
    {
        ChangePoints(points);

        GameObject drop = Object.Instantiate(Resources.Load<GameObject>("Pointdrop"), transform.position, Quaternion.identity);
        drop.transform.SetParent(null, true);
        drop.GetComponent<PuntosDrop>().Init(points);
    }

    /// <summary>
    /// Reinicia las estadísticas
    /// </summary>
    public void ResetStats()
    {
        Main.configuration.ChangeDificultad(Main.configuration.dificultad);
        Main.levelManager.ChangeCheckpoint(NombreCheckpoint.None);
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Mario"), LayerMask.NameToLayer("Enemies"), false);
        MarioState = 0;
        Puntos = 0;
        Monedas = 0;
        PuntosTotales = 0;
        TiempoTotal = 0;
    }

}
