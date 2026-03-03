using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Mario"))
        {
            collision.GetComponent<PlayerController>().InstaKill();
        }
        

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("PowerUp") || collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
    }
}
  

