using UnityEngine;

/// <summary>
/// Al colisionar cambia de nivel considerando el nivel como ganado
/// </summary>
public class EjecutarVictoria : MonoBehaviour
{
    [SerializeField] private NombreNiveles nombreNiveles;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Mario"))
        {
            Main.GameManager.Win(nombreNiveles);
        }
    }
}
