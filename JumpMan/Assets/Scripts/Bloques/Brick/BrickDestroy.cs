using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Clase para partícula de ladrillo
/// --- Desplazamiento creado mediante una fuerza ajustable 
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BrickDestroy : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float forceX = 5f;
    [SerializeField] private float forceY = 8f;
    [SerializeField] private float seconds = 3f;
    [SerializeField] private AudioClip _audioRotura;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(forceX, forceY);
        StartCoroutine(Destroy());
    }

    IEnumerator Destroy()
    {
        AudioManager.PlayAudio(_audioRotura);
        yield return new WaitForSeconds(seconds);
        if (transform.parent != null)
        {
            Destroy(transform.parent.gameObject);
        }

    }
}
