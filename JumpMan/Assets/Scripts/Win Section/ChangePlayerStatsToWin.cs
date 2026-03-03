using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase que cambia las estadísticas del jugador para que le sea más facil llegar a la meta
/// </summary>
public class ChangePlayerStatsToWin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Mario"))
        {
            collision.GetComponent<PlayerController>().ChangeStatsToWin();
            Destroy(gameObject);
        }
    }
}
