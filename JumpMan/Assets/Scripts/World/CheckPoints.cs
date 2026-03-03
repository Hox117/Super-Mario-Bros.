using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
[RequireComponent(typeof(Collision2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class CheckPoints : MonoBehaviour
{

    public NombreCheckpoint checkpoint;

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Mario"))
        {
            Main.levelManager.ChangeCheckpoint(checkpoint);
        }
    }



}
