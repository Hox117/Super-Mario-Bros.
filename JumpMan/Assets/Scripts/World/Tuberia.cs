using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public enum direccionTuberia
{
    Down, Right
}
public class Tuberia : MonoBehaviour
{
    [SerializeField] private direccionTuberia DirTuberia;
    [SerializeField] private NombreNiveles nomNiveles;
    [SerializeField] private NombreCheckpoint nomCheckpoint;

    [SerializeField] private AudioClip _audioTuberia;
    
   

    private void OnCollisionStay2D(Collision2D collision)
    {
        
        if (collision.collider.CompareTag("Mario"))
        {
            if (DirTuberia == direccionTuberia.Right && InputManager.Actions.Mario.Move.ReadValue<Vector2>() == Vector2.right && collision.collider.transform.position.y <= transform.position.y && collision.collider.GetComponent<PlayerController>().GetIsOnGround())
            {
                collision.collider.GetComponent<PlayerController>().AnimacionDerecha();
                StartCoroutine(waitToLoadZone());
            }
            if (DirTuberia == direccionTuberia.Down && InputManager.Actions.Mario.Crouch.IsPressed() && collision.collider.transform.position.y > transform.position.y)
            {
                collision.collider.GetComponent<PlayerController>().AnimacionTuberiaDown();
                collision.collider.transform.position = new Vector2(transform.position.x, collision.collider.transform.position.y);
                StartCoroutine(AnimacionBajada(collision.collider.gameObject));
                StartCoroutine(waitToLoadZone());
            }
        }

        IEnumerator waitToLoadZone(){
            AudioManager.PlayAudio(_audioTuberia);
            GetComponent<Collider2D>().enabled = false;
            yield return new WaitForSeconds(1.5f);
            Main.levelManager.ChangeCheckpoint(nomCheckpoint);
            Main.levelManager.ChangeZone(nomNiveles);
        }

        IEnumerator AnimacionBajada(GameObject Mario)
        {
            Mario.GetComponent<Animator>().SetBool("IsCrouch", false);
            Mario.GetComponent<Animator>().SetBool("Moving", false);

            float duracion = 1.5f;
            float tiempo = 0f;


            Vector2 inicio = Mario.transform.position;
            Vector2 destino = inicio + Vector2.down * 2f;

            while (tiempo < duracion)
            {
                // esperar 1 frame
                
                tiempo += Time.deltaTime;
                float t = tiempo / duracion;


                Mario.transform.position = Vector2.Lerp(inicio, destino, t);

                yield return null;

            }
            Mario.transform.position = destino;
        }
    }
}
