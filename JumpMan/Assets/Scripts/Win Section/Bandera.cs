using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// clase que gestiona el objeto bandera y ejecuta el fin del nivel
/// </summary>
public class Bandera : MonoBehaviour
{

    [SerializeField] AudioClip _audioBajada;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Mario"))
        {
            Main.eventManager.StopPause.Invoke();
            checkPuntosAltura(collision.gameObject.transform);
            GetComponent<Animator>().SetTrigger("BajadaBandera");
            collision.GetComponent<PlayerController>().WinBandera();
            collision.transform.position = new Vector2(transform.position.x, collision.transform.position.y);

            AudioManager.PlayAudio(_audioBajada);
        }

        void checkPuntosAltura(Transform Mario)
        {
            Transform[] children = GetComponentsInChildren<Transform>();

            int contadorAltura = 0;

            foreach (Transform child in children)
            {
                if (child == transform) continue;
                if (child.transform.position.y <= Mario.position.y)
                {
                    contadorAltura++;
                }
            }
            Debug.Log("Altura: " + contadorAltura);
            switch (contadorAltura)
            {
                case 0:
                    Main.GameManager.PointDrop(Mario, 100);
                    break;
                case 1:
                    Main.GameManager.PointDrop(Mario, 400);
                    break;
                case 2:
                    Main.GameManager.PointDrop(Mario, 800);
                    break;
                case 3:
                    Main.GameManager.PointDrop(Mario, 2000);
                    break;
                case 4:
                    Main.GameManager.ChangePoints(5000);
                    Main.GameManager.PointDrop(Mario, 0);
                    break;

            }
        }
    }
}
